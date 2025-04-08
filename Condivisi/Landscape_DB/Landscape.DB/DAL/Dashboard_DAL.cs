using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Dashboard_DAL : DALBase
    {
        public Dashboard_DAL() { }

        public SqlDataReader DashAcsUsersTenantStatsGet(int UserID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DashAcsUsersTenantStatsGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader DashAcsUserCountByTenantGet(int UserID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DashAcsUserCountByTenantGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader DashSiteAndSubByTenantGet(int UserID, int TenantID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DashSiteAndSubByTenantGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader DashCountInfoForDashboardGet(int UserID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DashCountInfoForDashboardGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader DashUserLoginHistoryGet(int userId, DateTime? startDate, DateTime? endDate)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DashUserLoginHistoryGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                
                if (startDate.HasValue)
                    oComm.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = startDate.Value;
                else
                    oComm.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = DBNull.Value;

                if (endDate.HasValue)
                    oComm.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = endDate.Value;
                else
                    oComm.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = DBNull.Value;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader DashDeviceCountByTenantGet(int UserId, int TenantId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DashDeviceCountByTenantGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserId;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantId;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader DashTenantAccessHistoryGet(int userId, int tenantId, DateTime? startDate, DateTime? endDate)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DashTenantAccessHistoryGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = tenantId;

                if (startDate.HasValue)
                    oComm.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = startDate.Value;
                else
                    oComm.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = DBNull.Value;

                if (endDate.HasValue)
                    oComm.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = endDate.Value;
                else
                    oComm.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = DBNull.Value;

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
