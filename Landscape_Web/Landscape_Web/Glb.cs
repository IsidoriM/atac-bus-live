using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Serialization.Formatters.Binary;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.SessionState;
using System.Threading;
using System.Globalization;
using System.Collections.Concurrent;
using System.Security.Cryptography;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.BLL;

using Landscape.Client;
using System.Net;

namespace Landscape.Web
{
    public class SessionClient
    {
        object Lock = new object();
        DateTime _LastUpdate;
        public Landscape_Client Client;
        public HttpSessionState Session;

        public DateTime LastUpdate
        {
            get { lock (Lock) return _LastUpdate; }
            set { lock (Lock) _LastUpdate = value; }
        }

        public SessionClient(Landscape_Client Client, HttpSessionState Session)
        {
            this.Client = Client;
            this.LastUpdate = DateTime.Now;
            this.Session = Session;
        }
    }

    public static class Glb
    {
        static ConcurrentDictionary<String, SessionClient> Clients =
                new ConcurrentDictionary<String, SessionClient>();

        public static bool ClientAlive(String ClientID)
        {
            SessionClient ClientFound = null;
            if (Clients.TryGetValue(ClientID, out ClientFound))
            {
                ClientFound.LastUpdate = DateTime.Now;
                return true;
            }
            else
            {
                return false;
            }
        }


        private static Landscape_Client CreateBaseLandscapeClient(Uri ServerUrl)
        {
            Landscape_Client client = new Landscape_Client(ServerUrl);
            client.CommandClosed += client_CommandClosed;
            client.AttribChange += client_AttribChange;
            client.CommandReceived += Client_CommandReceived;
            return client;
        }

        public static string SetConnectionToken(Uri ServerUrl, Cookie cookie, HttpSessionState Session)
        {
            String ClientID;
            Landscape_Client client = CreateBaseLandscapeClient(ServerUrl);

            client.SetConnectionCookie(cookie).Wait();
            ClientID = Guid.NewGuid().ToString();
            Clients.TryAdd(ClientID, new SessionClient(client, Session));
            Log.WriteInfo("Glb.Login CLIENT " + ClientID + " ADDED - ");
            return ClientID;
        }

        public static void RemoveOldClients()
        {
            //SessionClient ClientDel;
            //DateTime now = DateTime.Now;
            //foreach (var Client in Clients)
            //{
            //    if (now.Subtract((DateTime)Client.Value.LastUpdate).
            //        TotalMilliseconds > Properties.Settings.Default.ClientAliveTimeoutMs)
            //    {
            //        if (Clients.TryRemove(Client.Key, out ClientDel))
            //        {
            //            Log.WriteInfo("Glb.RemoveOldClients CLIENT " + Client.Key + " REMOVED ");
            //            //ClientDel.Session.Clear();
            //        }
            //    }
            //}
        }

        public static void RemoveClient(String ClientID)
        {
            if (ClientID == null)
                return;

            SessionClient ClientDel;
            Clients.TryRemove(ClientID, out ClientDel);

            if (ClientDel.Session != null)
            {
                ClientDel.Session["VARS"] = null;
                ClientDel.Session.Clear();
                ClientDel.Session.Abandon();
            }
        }

        public static String Login(Uri ServerUrl, String Username, String Password, HttpSessionState Session)
        {
            bool LoggedIn;
            String ClientID;
            Landscape_Client client = CreateBaseLandscapeClient(ServerUrl);

            LoggedIn = client.Login(Username, Password).Result;
            
            if (LoggedIn)
            {
                ClientID = Guid.NewGuid().ToString();
                Clients.TryAdd(ClientID, new SessionClient(client, Session));
                Log.WriteInfo("Glb.Login CLIENT " + ClientID + " ADDED - " + Username);
                return ClientID;
            }
            else
            {
                return "";
            }
        }

        private static void Client_CommandReceived(object sender, Command e)
        {
            try
            {
                foreach (String ConnectionID in SignalRConnections((Landscape_Client)sender).ToList())
                {
                    EventsHub.NotifyCommandReceive(e, ConnectionID);
                }
            }
            catch (Exception ex)
            {
            }
        }

        static List<String> SignalRConnections(Landscape_Client Client)
        {
            try
            {
                var client = Clients.FirstOrDefault(c => c.Value.Client == (Landscape_Client)Client);

                if (!EventsHub.Connections.ContainsKey(client.Value.Session.SessionID))
                    return new List<String>();

                return client.Value == null ? new List<String>() : EventsHub.Connections[client.Value.Session.SessionID];
            }
            catch (Exception ex)
            {
                return new List<String>();
            }
        }

        static void client_AttribChange(object sender, StatusAttrib e)
        {
            try
            {
                foreach (String ConnectionID in SignalRConnections((Landscape_Client)sender).ToList())
                {
                    EventsHub.NotifyAttribChange(e, ConnectionID);
                }
             }
            catch (Exception ex)
            {
            }
        }

        static void client_CommandClosed(object sender, Command e)
        {
            try
            {
                foreach (String ConnectionID in SignalRConnections((Landscape_Client)sender).ToList())
                {
                    EventsHub.NotifyCloseCommand(e, ConnectionID);
                }
            }
            catch (Exception ex)
            {
            }
        }

        public static Landscape_Client Api(String ClientID)
        {
            SessionClient ClientFound = null;
            if (Clients.TryGetValue(ClientID, out ClientFound))
                return ClientFound.Client;
            else
                return null;

            //if (Clients.ContainsKey(ClientID))
            //{
            //    return Clients[ClientID].Client;
            //}
            //else
            //{
            //    return null;
            //}
        }

        public static String AspNetRoleName(int RoleID)
        {
            if (RoleID == 1) return "Admin";
            else if (RoleID == 2) return "Operator";
            else if (RoleID == 3) return "ReadOnly";
            else if (RoleID == 4) return "System";
            else if (RoleID == 5) return "Technician";
            else if (RoleID == 6) return "AcsOperator";
            else if (RoleID == 7) return "NotifyOnly";
            else return "";
        }

        public static string GetMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert the byte array to hexadecimal string
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }
}
