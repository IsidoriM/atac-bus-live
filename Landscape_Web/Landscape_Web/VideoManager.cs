using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Web;
using System.Globalization;
using Landscape.Client;

namespace Landscape.Web
{
    public class StreamClient
    {
        public string StreamClientID;
        public Video VideoAshx;
        public DateTime LastAlive;

        public StreamClient(Video videoAshx, string streamClientID)
        {
            VideoAshx = videoAshx;
            StreamClientID = streamClientID;
        }
    }

    // Contiene i parametri di configurazione per lo streaming letti dal file Web.config 
    // e consente la gestione de client Video.ashx
    public static class VideoManager
    {
        static int clientTimeout = 10;
        static ThreadTimer CheckClients = new ThreadTimer(1000);
        static ConcurrentDictionary<string, StreamClient> Clients = null;
        static Dictionary<string, double> StreamSettings = null;

        public static void Init(string stringSettings)
        {
            if (StreamSettings == null)
            {
                string[] split;
                string settings = stringSettings + " ";

                StreamSettings = new Dictionary<string, double>();
                Clients = new ConcurrentDictionary<string, StreamClient>();

                foreach (string item in settings.Split(' '))
                {
                    split = item.Split('=');

                    if (split.Length < 2)
                        break;

                    StreamSettings.Add(split[0], double.Parse(split[1], CultureInfo.InvariantCulture));

                    CheckClients = new ThreadTimer(1000);
                    CheckClients.Elapsed += CheckClients_Elapsed;
                    CheckClients.Start();
                }
            }
        }

        private static void CheckClients_Elapsed(object sender, EventArgs e)
        {
            try
            {
                StreamClient item;

                if (Clients == null)
                    return;

                foreach (StreamClient client in Clients.Values.ToList())
                {
                    if (client.LastAlive != DateTime.MinValue && DateTime.Now.Subtract(client.LastAlive).TotalSeconds > clientTimeout)
                    {
                        client.VideoAshx = null;
                        Clients.TryRemove(client.StreamClientID, out item);
                        Log.WriteInfo($"REMOVED Video.ashx ID = {client.StreamClientID}");
                    }
                }
            }
            catch (Exception ex)
            {
            
            }
        }

        public static double Settings(string key)
        {
            try
            {
                return StreamSettings[key];
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// Restituisce una stringa contenente le informazioni sulla riproduzione (es. FPS, byterate) di un client
        /// </summary>
        public static string GetInfo(string streamClientID)
        {
            try
            {
                StreamClient item = null;

                if (Clients.TryGetValue(streamClientID, out item))
                    return item.VideoAshx == null ? "" : item.VideoAshx.GetStreamInfo();
                else
                    return "";
            }
            catch
            {
                return "";
            }
        }

        public static bool ContainsClient(string streamClientID)
        {
            return Clients.ContainsKey(streamClientID);
        }

        public static void SetAlive(string streamClientID)
        {
            try
            {
                StreamClient item = null;

                if (Clients.TryGetValue(streamClientID, out item))
                    item.LastAlive = DateTime.Now;
            }
            catch
            {

            }
        }

        /// <summary>
        /// Imposta la qualità dello streaming in base all'occupazione della banda e a quella disponibile stimata
        /// </summary>
        public static void SetQuality(string streamClientID, double connectionKbps)
        {
            try
            {
                StreamClient item = null;

                if (Clients.TryGetValue(streamClientID, out item) && item.VideoAshx != null)
                    item.VideoAshx.SetQuality(connectionKbps);
            }
            catch
            {

            }
        }

        public static void AddClient(string streamClientID, Video videoAshx)
        {
            try
            {
                StreamClient item = new StreamClient(videoAshx, streamClientID);
                Clients.AddOrUpdate(streamClientID, item, (key, old) => item);
            }
            catch
            {

            }
        }
    }


}   