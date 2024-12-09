using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class StatusHistoryStat_DAL : DALBase
    {
        public StatusHistoryStat_DAL()
        {
        }

        public SqlDataReader StatusHistoryStatGet(int UserID, int TenantID, StatusHistoryStatParam Params)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatusHistoryStatGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@GroupMode", SqlDbType.Int).Value = Params.GroupMode;
                oComm.Parameters.Add("@TimeMode", SqlDbType.Int).Value = Params.TimeMode;

                if (Params.DateFrom!=null)
                    oComm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = Params.DateFrom;

                if (Params.DateTo != null)
                    oComm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = Params.DateTo;

                oComm.Parameters.Add("@DeviceID", SqlDbType.VarChar).Value = Params.DeviceID;
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.VarChar).Value = Params.DeviceTypeID;
                oComm.Parameters.Add("@DeviceModelID", SqlDbType.VarChar).Value = Params.DeviceModelID;
                oComm.Parameters.Add("@LocationID", SqlDbType.VarChar).Value = Params.LocationID;
                oComm.Parameters.Add("@SiteID", SqlDbType.VarChar).Value = Params.SiteID;
                oComm.Parameters.Add("@AttribID", SqlDbType.VarChar).Value = Params.AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.VarChar).Value = Params.MultiAttribStateID;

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

        public SqlDataReader StatusHistoryStatListGet(int UserID, int TenantID, StatusHistoryStatListParam Params)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatusHistoryStatListGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = Params.DateFrom;
                oComm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = Params.DateTo;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = Params.DeviceTypeID;
                oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = Params.DeviceModelID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Params.LocationID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Params.SiteID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Params.MultiAttribStateID;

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
