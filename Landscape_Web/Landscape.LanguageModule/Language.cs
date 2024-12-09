using System;
using System.Web;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;

namespace Landscape.Web
{
    public delegate String LanguageFormatCallback(string Content);

    public class LangStream : MemoryStream
    {
        byte[] _tmpBuff;
        Stream _outputStream;
        string _requestedFile;
        bool acceptGzip = false;

        public static byte[] Compress(byte[] raw)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(memory, CompressionMode.Compress, true))
                {
                    gzip.Write(raw, 0, raw.Length);
                }

                return memory.ToArray();
            }
        }

        public void AppendBytes(ref byte[] dst, byte[] src)
        {
            var dstLen = dst.Length;
            Array.Resize(ref dst, dst.Length + src.Length);
            Array.Copy(src, 0, dst, dstLen, src.Length);
        }

        public LangStream(HttpApplication app)
        {
            this.acceptGzip = app.Request.Headers["Accept-Encoding"].Contains("gzip");
            _outputStream = app.Response.Filter;
            _requestedFile = app.Request.CurrentExecutionFilePath.Substring(1).Replace("/","\\");
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            byte[] locBuff = new byte[count];

            if (_tmpBuff == null) // buffer interno non inizializzato
                _tmpBuff = new byte[0];

            Array.Copy(buffer, offset, locBuff, 0, count);
            AppendBytes(ref _tmpBuff, locBuff);
        }

        public static int z = 0;

        public override void Flush()
        {
            base.Flush();

            if (_tmpBuff == null)
                return;

            string content = System.Text.Encoding.UTF8.GetString(_tmpBuff, 0, _tmpBuff.Length);

            content = LangManager.Parse(_requestedFile, content);

            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(content);

            if (acceptGzip && Landscape.LanguageModule.Properties.Settings.Default.EnableGzip)
            {
                byte[] compBuffer = Compress(buffer);
                _outputStream.Write(compBuffer, 0, compBuffer.Length);
            }
            else
            {
                _outputStream.Write(buffer, 0, buffer.Length);
            }
            
            _tmpBuff = null;
            _outputStream.Flush();
        }
    }

    public class LanguageModule : IHttpModule
    {
        public void Dispose()
        { }

        bool CheckRequest(HttpRequest Request)
        {
            bool check = false;
            String ext = Path.GetExtension(Request.FilePath);

            // caso particolare: la GET è verso un file .aspx, ma si sta generando un PDF
            if(Request.Params.Keys[0] == "par")
                return false;

            foreach(String extOK in Landscape.LanguageModule.Properties.Settings.Default.Extensions)
            {
                if (ext == extOK)
                {
                    check = true;
                    break;
                }
            }

            if (!check)
                return false;

            foreach (String fileKO in Landscape.LanguageModule.Properties.Settings.Default.ExcludeFiles)
            {
                if (Request.FilePath.Contains("/" + fileKO))
                    return false;
            }

            return true;
        }

        public void Init(HttpApplication context)
        {
            context.PreSendRequestHeaders += (o, e) =>
            {
                if (!CheckRequest(context.Request))
                    return;

                if (context.Request.Headers["Accept-Encoding"].Contains("gzip") && Landscape.LanguageModule.Properties.Settings.Default.EnableGzip)
                {
                    context.Response.Headers.Remove("Content-Encoding");
                    context.Response.AppendHeader("Content-Encoding", "gzip");
                }
            };

            context.BeginRequest += (o, e) =>
            {
                string path = context.Request.FilePath;
                string ext = context.Request.CurrentExecutionFilePathExtension;
                LangManager.Init(context.Application["LanguagePath"].ToString(), context.Request.ApplicationPath);

                // salvo il dizionario in Application così da essere accessibile
                // anche dai file .cs dell'applicazione web (es. export pdf)
                if (context.Application["LangFiles"] == null)
                    context.Application["LangFiles"] = LangManager.files;

                if (!CheckRequest(context.Request))
                    return;

                context.Response.Filter = new LangStream(context);
            };
        }
    }
}
