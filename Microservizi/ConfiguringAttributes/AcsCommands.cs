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
    public static class AcsCommandsUpdate
    {
        static ThreadTimer CmdTimer;

        public static void Start()
        {
            CmdTimer = new ThreadTimer(Global.AcsCommandsUpdateMs);
            CmdTimer.Elapsed += CmdTimer_Elapsed;
            CmdTimer.Start();
            CmdTimer_Elapsed(null, null);
        }

        static void CmdTimer_Elapsed(object sender, EventArgs e)
        {
            try
            {
                AcsCommand_BLL AcsCommand_bll = new AcsCommand_BLL();
                AcsCommand_bll.AcsCommandsUpd();
                AcsCommand_bll.CloseConnection();
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL AcsCommands.Elapsed: " + ex.Message, "CmdTimer_Elapsed", "AcsCommandsUpdate", "Landscape.ConfiguringAttributes", ex);
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR AcsCommands.Elapsed: " + ex.Message, "CmdTimer_Elapsed", "AcsCommandsUpdate", "Landscape.ConfiguringAttributes", ex);
            }
        }
    }
}