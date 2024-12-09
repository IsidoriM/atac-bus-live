using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class UserSite_DAL : DALBase
    {
        public UserSite_DAL()
        {
        }

        public SqlDataReader UserSiteGet(int UserSiteUserID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "UserSiteGet";
                oComm.Parameters.Add("@UserSiteUserID", SqlDbType.Int).Value = UserSiteUserID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UserSiteUpd(UserSite Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "UserSiteUpd";

            if (Item.@UserSiteID>0)
                oComm.Parameters.Add("@UserSiteID", SqlDbType.Int).Value = Item.@UserSiteID;

            oComm.Parameters.Add("@UserSiteUserID", SqlDbType.Int).Value = Item.UserSiteUserID;
            oComm.Parameters.Add("@UserSiteSiteID", SqlDbType.Int).Value = Item.UserSiteSiteID;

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

        public int UserSiteDel(int UserID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "UserSiteDel";
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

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
