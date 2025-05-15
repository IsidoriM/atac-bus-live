using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class UserCfg_DAL : DALBase
    {
        public UserCfg_DAL()
        {
        }

        public SqlDataReader UserCfgGet(int UserID, string UserCfgPageName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "UserCfgGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@UserCfgPageName", SqlDbType.VarChar).Value = UserCfgPageName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UserCfgUpd(UserCfgUpdParam Item)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "UserCfgUpd";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = Item.UserID;
            oComm.Parameters.Add("@UserCfgPageName", SqlDbType.VarChar).Value = Item.UserCfgPageName;
            oComm.Parameters.Add("@UserCfgKeyName", SqlDbType.VarChar).Value = Item.UserCfgKeyName;
            oComm.Parameters.Add("@PropName", SqlDbType.VarChar).Value = Item.PropName;
            oComm.Parameters.Add("@Value", SqlDbType.VarChar).Value = Item.Value;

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

        public int UserCfgAllUpd(UserCfgAllUpdParam Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "UserCfgAllUpd";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = Item.UserID;
            oComm.Parameters.Add("@UserCfgPageName", SqlDbType.VarChar).Value = Item.UserCfgPageName;
            oComm.Parameters.Add("@UserCfgKeyName", SqlDbType.VarChar).Value = Item.UserCfgKeyName;
            oComm.Parameters.Add("@UserCfgValue", SqlDbType.VarChar).Value = Item.UserCfgValue;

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
