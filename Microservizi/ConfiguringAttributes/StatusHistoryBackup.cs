using System;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

using Landscape.ConfiguringAttributes.Controllers;
using Landscape.LogController;

namespace Landscape.ConfiguringAttributes
{
    public class StatusHistoryBackup
    {
        static ThreadTimer TimerBackup;

        public static void Start()
        {
            TimerBackup = new ThreadTimer(86400000);
            TimerBackup.Elapsed += TimerBackup_Elapsed;
            TimerBackup.Start();
            StartBackup();
        }

        static void StartBackup()
        {
            try
            {
                int deleted;
                Status_BLL status_bll = new Status_BLL();
                deleted = status_bll.StatusHistoryBackup(   Global.HistoryRetentionDays,
                                                            Global.EnableHistoryClean,
                                                            Global.EnableHistoryBackup);
                status_bll.CloseConnection();
                Log.WriteInfo(String.Format("Status history backup completed ({0} records)", deleted), "StartBackup()", "StatusHistoryBackup", "Landscape.ConfiguringAttributes");
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL StatusHistoryBackup.Elapsed: " + ex.Message, "StartBackup()", "StatusHistoryBackup", "Landscape.ConfiguringAttributes", ex);
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR StatusHistoryBackup.Elapsed: " + ex.Message, "StartBackup()", "StatusHistoryBackup", "Landscape.ConfiguringAttributes", ex);
            }
        }

        static void TimerBackup_Elapsed(object sender, EventArgs e)
        {
            StartBackup();
        }
    }
}