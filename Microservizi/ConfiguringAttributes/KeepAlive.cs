using System;
using System.Linq;
using System.Web;
using System.Net.Http;
using System.Web.Http;
using System.Threading;
using Landscape.ConfiguringAttributes.Controllers;
using System.Collections.Generic;
using System.Collections.Concurrent;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ConfiguringAttributes
{
    public static class PMLStatus
    {
        static ThreadTimer TimerPML;
        static ThreadTimer TimerStartDelay;
        static ConcurrentDictionary<int, StatusPML> status = new ConcurrentDictionary<int, StatusPML>();

        public class StatusPML
        {
            public bool?        IsOnline    { get; set; }
            public DateTime?    LastAlive   { get; set; }
            public int          SiteID      { get; set; }

            public StatusPML(bool? _IsOnline, DateTime? _LastAlive, int _SiteID)
            {
                IsOnline = _IsOnline;
                LastAlive = _LastAlive;
                SiteID = _SiteID;
            }
        }

        public static void Start()
        {
            try
            {
                TimerPML = new ThreadTimer(Global.CheckAliveMs);
                TimerPML.Elapsed += TimerPML_Elapsed;

                Device_BLL device_bll = new Device_BLL();
                List<Device> devicePML = device_bll.DeviceGet(-1,-1,0,3,0,0,0,0,0,0,0,null,null,null);
                device_bll.CloseConnection();

                devicePML.ForEach(x =>
                {
                    status.TryAdd((int)x.DeviceID, new StatusPML(null, null, x.DeviceSiteID));
                });

                // wait for clients reconnection
                TimerStartDelay = new ThreadTimer(Global.CheckAliveStartDelayMs);
                TimerStartDelay.Elapsed += TimerStartDelay_Elapsed;
                TimerStartDelay.Start();
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR KeepAlive.Start: " + ex.Message, "Start()", "KeepAlive.cs", "Landscape.ConfiguringAttributes", ex);
            }
        }

        static void TimerStartDelay_Elapsed(object sender, EventArgs e)
        {
            TimerStartDelay.Stop();
            TimerPML.Start();
        }

        static void TimerPML_Elapsed(object sender, EventArgs e)
        {
            try
            {
                StatusPML device;

                foreach (int deviceID in status.Keys)
                {
                    if (!status.TryGetValue(deviceID, out device))
                        continue;

                    if (device.LastAlive == null ||
                        DateTime.Now.Subtract((DateTime)device.LastAlive).
                        TotalMilliseconds > Global.KeepAliveTimeoutMs)  // PML timeout  
                    {

                        if (device.IsOnline != null && !(bool)device.IsOnline)
                            continue;

                        SendPmlAlarm(deviceID, false);
                        device.IsOnline = false;
                        status.AddOrUpdate(deviceID, device, (key, old) => device);
                    }
                    else // PML online
                    {
                        if (device.IsOnline != null && (bool)device.IsOnline)
                            continue;

                        SendPmlAlarm(deviceID, true);
                        device.IsOnline = true;
                        status.AddOrUpdate(deviceID, device, (key, old) => device);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR KeepAlive.TimerPML: " + ex.Message, "TimerPML_Elapsed", "KeepAlive.cs", "Landscape.ConfiguringAttributes", ex);
            }
        }

        public static void KeepAlive(int DeviceID)
        {
            try
            {
                StatusPML device;
                if (status.TryGetValue(DeviceID, out device))
                        device.LastAlive = DateTime.Now;
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR KeepAlive.KeepAlive: " + ex.Message, "KeepAlive", "KeepAlive.cs", "Landscape.ConfiguringAttributes", ex);
            }
        }

        static void SendPmlAlarm(int PmlDeviceID, bool IsOnline)
        {
            int[] Site = new int[] { };
            int[] PmlDevice = new int[] { };
            int StatusHistoryID = 0;
            string[] commands = null;
            
            Status_BLL status_bll = new Status_BLL();
            StatusUpdParams param = new StatusUpdParams();

            param.DeviceID = PmlDeviceID;
            param.AttribID = Global.PmlNetworkStatusAttribID;
            param.MultiAttribStateID = IsOnline ? Global.PmlOnlineMultiAttribStateID : Global.PmlOfflineMultiAttribStateID;
            status_bll.StatusUpd(-1, param, ref Site, ref PmlDevice, ref StatusHistoryID, ref commands);

            if (param.MultiAttribStateID > 0) // i cambiamenti di stato vengono segnalati in tempo reale alla pagina web via SignalR
            {
                StatusAttrib attr = status_bll.StatusDisplayGet(param);
                EventsHub.NotifyAttribChange(attr);
            }

            foreach (int PmlID in PmlDevice)
            {
                if (PmlID > 0)
                    CommandController.SetPmlLastUpdate(PmlID);
            }

            foreach (int SiteID in Site)
            {
                if (SiteID > 0)
                    StatusController.SetSiteLastUpdate(SiteID);
            }

            status_bll.CloseConnection();
        }
    }
}