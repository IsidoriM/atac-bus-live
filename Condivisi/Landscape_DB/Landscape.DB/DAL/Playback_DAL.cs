using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Playback_DAL : DALBase
    {
        public Playback_DAL()
        {
        }

        public SqlDataReader StatusHistoryPlaybackInfoGet(int StatusHistoryID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatusHistoryPlaybackInfoGet";
                oComm.Parameters.Add("@StatusHistoryID", SqlDbType.Int).Value = StatusHistoryID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
