using System;
using System.Linq;
using System.Web;
using System.Net.Http;
using System.Web.Http;
using System.Threading;
using Landscape.HistoricalDevicesData.Controllers;
using System.Collections.Generic;
using System.Collections.Concurrent;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.HistoricalDevicesData
{
    public static class KeepAliveCommand
    {
        static ThreadTimer Timer;

        public static void Start()
        {
            try
            {
                Timer = new ThreadTimer(Global.CommandAliveMs);
                Timer.Elapsed += Timer_Elapsed;
                Timer.Start();

            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR KeepAliveCommand.Start: " + ex.Message, "Start()", "KeepAliveCommand", "Landscape.HistoricalDevicesData", ex);
            }
        }

        public static void SendAliveCommand()
        {
            Command item = new Command();

            item.CommandID = -1;
            item.CommandDeviceID = -1;
            item.CommandPmlDeviceID = -1;
            item.CommandTypeID = -1;
            item.CommandUserID = -1;
            item.CommandDate = DateTime.Now;
            item.CommandParams = "SignalR connection test";

            EventsHub.NotifyCommand(item);
        }

        static void Timer_Elapsed(object sender, EventArgs e)
        {
            try
            {
               SendAliveCommand();
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR KeepAliveCommand.TimerPML: " + ex.Message, "Timer_Elapsed", "KeepAliveCommand", "Landscape.HistoricalDevicesData", ex);
            }
        }

       
    }
}