using System;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;

using Landscape.DB.DML;
using System.Web.Http;

namespace Landscape.HistoricalDevicesData
{
    [HubName("eventsHub")]
    //[AllowAnonymous] //[Authorize(Roles = "Admin, Operator, System, ReadOnly")]
    public class EventsHub : Hub
    {
        private static IHubContext hubContext = GlobalHost.ConnectionManager.GetHubContext<EventsHub>();
        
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

        public static void NotifyAttribChange(StatusAttrib Item)
        {
            hubContext.Clients.All.onAttribChange(Item);
        }


        public void onCommandClose(Command Item)
        {
            Clients.Caller.onCommandClose(Item);
        }

        public static void NotifyCloseCommand(Command Item)
        {
            hubContext.Clients.All.onCommandClose(Item);
        }



        public void onStreamChange(DateTime Item)
        {
            Clients.Caller.onStreamChange(Item);
        }

        public static void NotifyStreamChange()
        {
            hubContext.Clients.All.onStreamChange(DateTime.Now);
        }
    }

}