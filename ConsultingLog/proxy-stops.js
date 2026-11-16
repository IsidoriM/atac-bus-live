/**
 * Proxy locale per l'API fermate.
 *
 * La pagina percorsi.html gira su un'origine diversa dal server delle fermate
 * (porta 3111), che non invia le intestazioni CORS: questo piccolo proxy
 * inoltra le richieste /api/stops/nearby e aggiunge le intestazioni necessarie.
 *
 * Avvio:  node proxy-stops.js        (porta 3112)
 */
const http = require('http');
const https = require('https');

const PORT = Number(process.env.PORT || 3112);
const TARGET = process.env.STOPS_API || 'http://localhost:3111';

const server = http.createServer((req, res) => {
  res.setHeader('Access-Control-Allow-Origin', '*');
  res.setHeader('Access-Control-Allow-Methods', 'GET,OPTIONS');
  res.setHeader('Access-Control-Allow-Headers', 'Content-Type,Accept');

  if (req.method === 'OPTIONS') {
    res.writeHead(204).end();
    return;
  }

  if (!req.url.startsWith('/api/stops/nearby')) {
    res.writeHead(404, { 'Content-Type': 'application/json; charset=utf-8' });
    res.end(JSON.stringify({ error: 'Endpoint non gestito dal proxy: usare /api/stops/nearby' }));
    return;
  }

  const url = new URL(req.url, TARGET);
  const client = url.protocol === 'https:' ? https : http;

  const upstream = client.get(url, { headers: { Accept: 'application/json' } }, (upstreamRes) => {
    res.writeHead(upstreamRes.statusCode || 502, {
      'Content-Type': upstreamRes.headers['content-type'] || 'application/json; charset=utf-8'
    });
    upstreamRes.pipe(res);
  });

  upstream.on('error', (err) => {
    res.writeHead(502, { 'Content-Type': 'application/json; charset=utf-8' });
    res.end(JSON.stringify({ error: 'Server fermate non raggiungibile: ' + err.message }));
  });

  upstream.setTimeout(30000, () => {
    upstream.destroy(new Error('timeout'));
  });
});

server.listen(PORT, () => {
  console.log(`Proxy fermate su http://localhost:${PORT} -> ${TARGET}`);
});
