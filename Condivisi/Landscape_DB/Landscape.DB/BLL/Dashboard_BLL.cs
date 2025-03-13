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

        public List<DashboardStatsUsersTenant> UsersTenantStatsGet(int UserID)
        {
            List<DashboardStatsUsersTenant> Lista = new List<DashboardStatsUsersTenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.UsersTenantStatsGet(UserID);
                while (oReader.Read())
                {
                    DashboardStatsUsersTenant item = new DashboardStatsUsersTenant
                    {
                        TenantID = Util.NullNumberToZero(oReader["TenantID"]),
                        TenantName = Util.NullStringToEmpty(oReader["TenantName"]),
                        UserCount = Util.NullNumberToZero(oReader["UserCount"])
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

        public List<DashboardStatsAcsUser> AcsUserCountByTenantGet(int UserID)
        {
            List<DashboardStatsAcsUser> Lista = new List<DashboardStatsAcsUser>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserCountByTenantGet(UserID);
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

        public List<DashboardStatsSite> SiteAndSubByTenantGet(int TenantID)
        {
            List<DashboardStatsSite> Lista = new List<DashboardStatsSite>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteAndSubByTenantGet(TenantID);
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

        public DashboardStatsCountInfo CountInfoForDashboardGet(int UserID)
        {
            DashboardStatsCountInfo summary = new DashboardStatsCountInfo();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.CountInfoForDashboardGet(UserID);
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


    }
}


