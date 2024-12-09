using System;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System.Collections.Generic;
using System.Collections.Concurrent;

using Landscape.DB.DML;

namespace Landscape.Web
{
    [HubName("eventsHub")]
    public class EventsHub : Hub
    {
        public static ConcurrentDictionary<String, List<String>> Connections = new ConcurrentDictionary<String, List<String>>();
        private static IHubContext hubContext = GlobalHost.ConnectionManager.GetHubContext<EventsHub>();

        public override Task OnConnected()
        {
            String SessionID = Context.RequestCookies["ASP.NET_SessionId"].Value;

            if(Connections.ContainsKey(SessionID))
            {
                Connections[SessionID].Add(Context.ConnectionId);
            }
            else
            {
                List<String> Clients = new List<String>();
                Clients.Add(Context.ConnectionId);
                Connections.TryAdd(SessionID, Clients);
            }

            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            try
            {
                List<String> Out;
                String SessionID = Context.RequestCookies["ASP.NET_SessionId"].Value;

                if (Connections.ContainsKey(SessionID))
                {
                    Connections[SessionID].Remove(Context.ConnectionId);

                    if (Connections[SessionID].Count == 0)
                        Connections.TryRemove(SessionID, out Out);
                }
                
            }
            catch(Exception ex)
            {
            
            }

            return base.OnDisconnected(stopCalled);
        }

        public void onCommandReceive(Command Item)
        {
            Clients.Caller.onCommandReceive(Item);
        }

        public static void NotifyCommand(Command Item)
        {
            hubContext.Clients.All.onCommandReceive(Item);
        }

        public void onAttribChange(Command Item)
        {
            Clients.Caller.onAttribChange(Item);
        }

        public static void NotifyAttribChange(StatusAttrib Item, String ConnectionID)
        {
            hubContext.Clients.Client(ConnectionID).onAttribChange(Item);
        }

        public void onCommandClose(Command Item)
        {
            Clients.Caller.onCommandClose(Item);
        }

        public static void NotifyCloseCommand(Command Item, String ConnectionID)
        {
            hubContext.Clients.Client(ConnectionID).onCommandClose(Item);
        }

        public static void NotifyCommandReceive(Command Item, String ConnectionID)
        {
            hubContext.Clients.Client(ConnectionID).onCommandReceive(Item);
        }

        public void onStreamChange(DateTime Item)
        {
            Clients.Caller.onStreamChange(Item);
        }

        public static void NotifyStreamChange(String ConnectionID)
        {
            hubContext.Clients.Client(ConnectionID).onStreamChange(DateTime.Now);
        }
    }

}