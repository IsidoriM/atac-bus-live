using System;
using System.Linq;
using System.Data.SqlClient;
using Landscape.ConfiguringAttributes.Controllers;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;


namespace Landscape.ConfiguringAttributes
{
    public static class StreamClean
    {
        static ThreadTimer StreamTimer;

        public static void Start()
        {
            StreamTimer = new ThreadTimer(5000);
            StreamTimer.Elapsed += StatusTimer_Elapsed;
            StreamTimer.Start();
            StatusTimer_Elapsed(null, null);
        }

        static void StatusTimer_Elapsed(object sender, EventArgs e)
        {
            try
            {
                int result;
                Stream_BLL stream_bll = new Stream_BLL();
                result = stream_bll.StreamClean();
                stream_bll.CloseConnection();

                if (result > 0)
                    EventsHub.NotifyStreamChange();
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR StreamClean.Elapsed: " + ex.Message, "StatusTimer_Elapsed", "StreamClean", "Landscape.ConfiguringAttributes", ex);
            }
        }
    }
}