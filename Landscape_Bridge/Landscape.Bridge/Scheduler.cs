using System;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

using Landscape.Server.Controllers;
using Landscape.WebSite.Controllers;
using CallBridge;
using corespace;

namespace Landscape.Server
{
    public class Scheduler
    {
        static ThreadTimer TimerSked;

        public static void Start()
        {
            TimerSked = new ThreadTimer(60000);
            TimerSked.Elapsed += TimerSked_Elapsed;
            TimerSked.Start();
            TimerSked_Elapsed(null, null);
        }

        static void TimerSked_Elapsed(object sender, EventArgs e)
        {
            try
            {
                int ret;
                int PrevSkedID = 0;
                Command cmd;
                CommandResult cmdRet;
                List<SkedCurrentAction> skedPml = new List<SkedCurrentAction>();
                Sked_BLL Sked_bll = new Sked_BLL();
                skedPml = Sked_bll.SkedExec();
                
                foreach (SkedCurrentAction action in skedPml)
                {
                    if (PrevSkedID > 0 && PrevSkedID != action.SkedID)
                        ret = Sked_bll.SkedDone(PrevSkedID);

                    cmd = new Command();
                    cmd.CommandUserID = -1;
                    cmd.CommandPmlDeviceID = 0;
                    cmd.Direct = true;
                    cmd.CommandDeviceID = action.SkedActionDeviceID;
                    cmd.CommandTypeID = action.SkedActionCommandTypeID;

                 //   this.CallPost(core.getUrl($"Command/CommandAdd"), core.Content<Command>(cmd));
                    PrevSkedID = action.SkedID;
                }

                if (PrevSkedID > 0)
                    ret = Sked_bll.SkedDone(PrevSkedID);

                Sked_bll.CloseConnection();
            }
            catch (SqlException ex)
            {
               // Log.WriteError("ERROR SQL Scheduler.SkedExec: " + ex.Message, "TimerSked_Elapsed", "Scheduler", "Landscape.Bridge", ex);
            }
            catch (Exception ex)
            {
               // Log.WriteError("ERROR Scheduler.SkedExec: " + ex.Message, "TimerSked_Elapsed", "Scheduler", "Landscape.Bridge", ex);
            }
        }
    }
}