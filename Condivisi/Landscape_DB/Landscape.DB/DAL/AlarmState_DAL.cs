using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class AlarmState_DAL : DALBase
    {
        public AlarmState_DAL()
        {
        }

        public SqlDataReader AlarmStateGet(int AlarmStateID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AlarmStateGet";
                oComm.Parameters.Add("@AlarmStateID", SqlDbType.Int).Value = AlarmStateID;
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
