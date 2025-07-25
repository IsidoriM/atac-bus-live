using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;
using Landscape.DB.DML.Dashboard;

namespace Landscape.DB.BLL
{
    public class Dashboard_BLL : BLLBase
    {
        private Dashboard_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Dashboard_BLL()
        {
            ItemDAL = new Dashboard_DAL();
        }

        public List<DashboardStatsUsersTenant> DashAcsUsersTenantStatsGet(int UserID)
        {
            List<DashboardStatsUsersTenant> Lista = new List<DashboardStatsUsersTenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DashAcsUsersTenantStatsGet(UserID);
                while (oReader.Read())
                {
                    DashboardStatsUsersTenant item = new DashboardStatsUsersTenant
                    {
                        TenantID = Util.NullNumberToZero(oReader["TenantID"]),
                        TenantName = Util.NullStringToEmpty(oReader["TenantName"]),
                        AcsUserCount = Util.NullNumberToZero(oReader["AcsUserCount"]),
                        DeviceCount = Util.NullNumberToZero(oReader["DeviceCount"]),
                        SiteCount = Util.NullNumberToZero(oReader["SiteCount"])
                    };

                    Lista.Add(item);
                }
                oReader.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;

        }

        public List<DashboardStatsAcsUser> DashAcsUserCountByTenantGet(int UserID)
        {
            List<DashboardStatsAcsUser> Lista = new List<DashboardStatsAcsUser>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DashAcsUserCountByTenantGet(UserID);
                while (oReader.Read())
                {
                    DashboardStatsAcsUser item = new DashboardStatsAcsUser
                    {
                        TenantID = Util.NullNumberToZero(oReader["TenantID"]),
                        TenantName = Util.NullStringToEmpty(oReader["TenantName"]),
                        AcsUserCount = Util.NullNumberToZero(oReader["AcsUserCount"]),
                        IsCurrentUser = Util.NullNumberToZero(oReader["IsCurrentUser"]) == 1
                    };

                    Lista.Add(item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<DashboardStatsSite> DashSiteAndSubByTenantGet(int UserID, int TenantID)
        {
            List<DashboardStatsSite> Lista = new List<DashboardStatsSite>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DashSiteAndSubByTenantGet(UserID, TenantID);
                while (oReader.Read())
                {
                    DashboardStatsSite item = new DashboardStatsSite
                    {
                        SiteID = Util.NullNumberToZero(oReader["SiteID"]),
                        SiteName = Util.NullStringToEmpty(oReader["SiteName"]),
                        SiteSubtypeID = Util.NullNumberToZero(oReader["SiteSubtypeID"]),
                        SiteSubtypeName = Util.NullStringToEmpty(oReader["SiteSubtypeName"]),
                        SiteTypeID = Util.NullNumberToZero(oReader["SiteTypeID"]),
                        SiteTypeName = Util.NullStringToEmpty(oReader["SiteTypeName"])
                    };

                    Lista.Add(item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public DashboardStatsCountInfo DashCountInfoForDashboardGet(int UserID)
        {
            DashboardStatsCountInfo summary = new DashboardStatsCountInfo();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DashCountInfoForDashboardGet(UserID);
                if (oReader.Read())
                {
                    summary.TenantCount = Util.NullNumberToZero(oReader["TenantCount"]);
                    summary.AcsUserCount = Util.NullNumberToZero(oReader["AcsUserCount"]);
                    summary.DeviceCount = Util.NullNumberToZero(oReader["DeviceCount"]);
                    summary.AccessCount = Util.NullNumberToZero(oReader["AccessCount"]);
                    summary.SiteCount = Util.NullNumberToZero(oReader["SiteCount"]);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return summary;
        }

        public List<DashboardStatsUserLoginHistory> DashUserLoginHistoryGet(int userId, string startDate, string endDate)
        {
            List<DashboardStatsUserLoginHistory> loginHistoryList = new List<DashboardStatsUserLoginHistory>();
            SqlDataReader oReader;

            DateTime? parsedStartDate = null;
            DateTime? parsedEndDate = null;

            try
            {
                if (!string.IsNullOrEmpty(startDate))
                {
                    if (DateTime.TryParse(startDate, out DateTime parsedDate))
                        parsedStartDate = parsedDate;
                    else
                        throw new ArgumentException("Formato StartDate non valido.");
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    if (DateTime.TryParse(endDate, out DateTime parsedDate))
                        parsedEndDate = parsedDate;
                    else
                        throw new ArgumentException("Formato EndDate non valido.");
                }

                oReader = ItemDAL.DashUserLoginHistoryGet(userId, parsedStartDate, parsedEndDate);
                while (oReader.Read())
                {
                    DashboardStatsUserLoginHistory history = new DashboardStatsUserLoginHistory
                    {
                        AuditTrailDate = Util.NullDateTimeToMin(oReader["AuditTrailDate"]),
                        AuditTrailIPAddress = Util.NullStringToEmpty(oReader["AuditTrailIPAddress"]),
                        Status = Util.NullNumberToZero(oReader["Status"])
                    };
                    loginHistoryList.Add(history);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return loginHistoryList;
        }

        public List<DashDeviceCountByTenant> DashDeviceCountByTenantGet(int UserId, int TenantId)
        {
            List<DashDeviceCountByTenant> deviceList = new List<DashDeviceCountByTenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DashDeviceCountByTenantGet(UserId, TenantId);
                while (oReader.Read())
                {
                    DashDeviceCountByTenant deviceInfo = new DashDeviceCountByTenant
                    {
                        TenantID = Util.NullNumberToZero(oReader["TenantID"]),
                        TenantName = Util.NullStringToEmpty(oReader["TenantName"]),
                        DeviceID = Util.NullNumberToZero(oReader["DeviceID"]),
                        DeviceName = Util.NullStringToEmpty(oReader["DeviceName"]),
                        DeviceModelName = Util.NullStringToEmpty(oReader["DeviceModelName"]),
                        DeviceTypeName = Util.NullStringToEmpty(oReader["DeviceTypeName"]),
                        DeviceStatus = Util.NullStringToEmpty(oReader["DeviceStatus"]),
                        DeviceCount = Util.NullNumberToZero(oReader["DeviceCount"]),
                        IconID = Util.NullNumberToZero(oReader["IconID"]),
                        AcsUsersCount = Util.NullNumberToZero(oReader["AcsUsersCount"])

                    };
                    deviceList.Add(deviceInfo);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return deviceList;
        }

        public List<DashTenantAccessHistory> DashTenantAccessHistoryGet(int userId, int tenantId, string startDate, string endDate)
        {
            List<DashTenantAccessHistory> accessList = new List<DashTenantAccessHistory>();
            SqlDataReader oReader;


            DateTime? parsedStartDate = null;
            DateTime? parsedEndDate = null;

            try
            {

                if (!string.IsNullOrEmpty(startDate))
                {
                    if (DateTime.TryParse(startDate, out DateTime parsedDate))
                        parsedStartDate = parsedDate;
                    else
                        throw new ArgumentException("Formato StartDate non valido.");
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    if (DateTime.TryParse(endDate, out DateTime parsedDate))
                        parsedEndDate = parsedDate;
                    else
                        throw new ArgumentException("Formato EndDate non valido.");
                }

                oReader = ItemDAL.DashTenantAccessHistoryGet(userId, tenantId, parsedStartDate, parsedEndDate);
                while (oReader.Read())
                {
                    DashTenantAccessHistory accessInfo = new DashTenantAccessHistory
                    {
                        AcsAccessDate = Util.NullDateTimeToMin(oReader["AcsAccessDate"]),
                        AcsUserName = Util.NullStringToEmpty(oReader["AcsUserName"]),
                        AcsUserLastName = Util.NullStringToEmpty(oReader["AcsUserLastName"]),
                        TenantID = Util.NullNumberToZero(oReader["TenantID"]),
                        TenantName = Util.NullStringToEmpty(oReader["TenantName"]),
                        AcsEventName = Util.NullStringToEmpty(oReader["AcsEventName"]),
                        AcsEventAuthorized = Util.NullStringToEmpty(oReader["AcsEventAuthorized"]),
                        AccessCount = Util.NullNumberToZero(oReader["AccessCount"]),
                        AcsAccessID = Util.NullNumberToZero(oReader["AcsAccessID"]),
                        TotalAccessCount = Util.NullNumberToZero(oReader["TotalAccessCount"])
                    };
                    accessList.Add(accessInfo);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return accessList;
        }


    }
}


