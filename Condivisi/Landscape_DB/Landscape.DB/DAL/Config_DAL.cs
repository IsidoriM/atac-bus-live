using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Config_DAL : DALBase
    {
        public Config_DAL()
        {
        }

        public SqlDataReader ConfigGet(int ConfigID, int ConfigIDMin, int ConfigIDMax, String ConfigName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ConfigGet";
                oComm.Parameters.Add("@ConfigID", SqlDbType.Int).Value = ConfigID;

                if (ConfigIDMin>0)
                    oComm.Parameters.Add("@ConfigIDMin", SqlDbType.Int).Value = ConfigIDMin;

                if (ConfigIDMax>0)
                    oComm.Parameters.Add("@ConfigIDMax", SqlDbType.Int).Value = ConfigIDMax;

                if (ConfigName != null)
                    oComm.Parameters.Add("@ConfigName", SqlDbType.VarChar).Value = ConfigName;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int ConfigUpd(Config Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ConfigUpd";

            oComm.Parameters.Add("@ConfigID", SqlDbType.Int).Value = Item.ConfigID;
            oComm.Parameters.Add("@ConfigValue1", SqlDbType.VarChar).Value = Item.ConfigValue1;
            oComm.Parameters.Add("@ConfigValue2", SqlDbType.VarChar).Value = Item.ConfigValue2;
            oComm.Parameters.Add("@ConfigValue3", SqlDbType.VarChar).Value = Item.ConfigValue3;
            oComm.Parameters.Add("@ConfigValue4", SqlDbType.VarChar).Value = Item.ConfigValue4;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
