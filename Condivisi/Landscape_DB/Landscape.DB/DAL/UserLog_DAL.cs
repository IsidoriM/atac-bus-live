using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class UserLog_DAL : DALBase
    {
        public UserLog_DAL()
        {
        }

        public SqlDataReader UserLogGet(int UserID,
                                        int TenantID,
                                        UserLogGetParam Params)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "UserLogGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@Mode", SqlDbType.Int).Value = Params.Mode;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Params.SiteID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Params.LocationID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;
                oComm.Parameters.Add("@TicketID", SqlDbType.Int).Value = Params.TicketID;
                oComm.Parameters.Add("@LogUserID", SqlDbType.Int).Value = Params.LogUserID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
                oComm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = Params.DateFrom;
                oComm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = Params.DateTo;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = Params.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = Params.PageSize;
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
