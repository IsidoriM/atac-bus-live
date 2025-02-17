using System;
using System.Linq;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;


namespace Landscape.HistoricalDevicesData
{
    public static class StatsCount
    {
        static ThreadTimer StatsTimer;
        static int LastMinDone = -1;

        public static void Start()
        {
            StatsTimer = new ThreadTimer(10000);
            StatsTimer.Elapsed += StatsTimer_Elapsed;
            StatsTimer.Start();
            StatsTimer_Elapsed(null, null);
        }

        static void StatsTimer_Elapsed(object sender, EventArgs e)
        {
            try
            {
                DateTime now = DateTime.Now;
                if (LastMinDone != now.Minute && now.Minute % Global.StatCountSampleMins == 0)
                {
                    StatCount_BLL statcount_bll = new StatCount_BLL();
                    int xx = statcount_bll.StatCountSampling();
                    statcount_bll.CloseConnection();
                    LastMinDone = now.Minute;
                }
            }
            catch (SqlException ex)
            {
                //Log.WriteError("ERROR SQL StatsCount.Elapsed: " + ex.Message);
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR StatsCount.Elapsed: " + ex.Message, "StatsTimer_Elapsed", "StatsCount", "Landscape.HistoricalDevicesData", ex);
            }
        }
    }
}