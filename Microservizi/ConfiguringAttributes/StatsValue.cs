using System;
using System.Linq;
using System.Data.SqlClient;    
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;


namespace Landscape.ConfiguringAttributes
{
    public static class StatsValue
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
                if (LastMinDone != now.Minute && now.Minute % Global.StatValueSampleMins == 0)
                {
                    StatValue_BLL statvalue_bll = new StatValue_BLL();
                    int xx = statvalue_bll.StatValueExec(Global.EnableStatClean ? Global.StatCleanMaxMonths : 0);
                    statvalue_bll.CloseConnection();
                    LastMinDone = now.Minute;
                }
            }
            catch (SqlException ex)
            {
                //Log.WriteError("ERROR SQL StatsValue.Elapsed: " + ex.Message);
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR StatsValue.Elapsed: " + ex.Message, "StatsTimer_Elapsed", "StatsValue", "Landscape.ConfiguringAttributes", ex);
            }
        }
    }
}