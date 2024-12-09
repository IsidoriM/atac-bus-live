using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class NotifyLevelAllow_DAL : DALBase
    {
        public NotifyLevelAllow_DAL()
        {
        }

        public SqlDataReader NotifyLevelAllowAttribGet(int DeviceID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyLevelAllowAttribGet";
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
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
