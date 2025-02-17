using System;
using System.Linq;
using System.Data.SqlClient;
using Landscape.HistoricalDevicesData.Controllers;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;


namespace Landscape.HistoricalDevicesData
{
    public static class DelayedStatus
    {
        static ThreadTimer StatusTimer;

        public static void Start()
        {
            StatusTimer = new ThreadTimer(Global.CheckDelayedStatusMs);
            StatusTimer.Elapsed += StatusTimer_Elapsed;
            StatusTimer.Start();
            StatusTimer_Elapsed(null, null);
        }

        static void StatusTimer_Elapsed(object sender, EventArgs e)
        {
            try
            {
                int[] SitesID = new int[] { }, CmdPmlDeviceID = new int[] { };

                Status_BLL status_bll = new Status_BLL();
                status_bll.StatusDelayedExec(ref SitesID, ref CmdPmlDeviceID);
                status_bll.CloseConnection();

                foreach (int PmlID in CmdPmlDeviceID)
                {
                    CommandController.SetPmlLastUpdate(PmlID);
                }

                foreach (int SiteID in SitesID)
                {
                    StatusController.SetSiteLastUpdate(SiteID);
                }
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR DelayedStatus.Elapsed: " + ex.Message, "StatusTimer_Elapsed", "DelayedStatus", "Landscape.HistoricalDevicesData", ex);
            }
        }
    }
}