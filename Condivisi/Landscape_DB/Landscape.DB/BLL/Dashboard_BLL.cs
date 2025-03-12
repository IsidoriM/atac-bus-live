using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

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

        public List<DashboardStats> UsersTenantStatsGet(int UserID)
        {
            DashboardStats _Item = default(DashboardStats);
            List<DashboardStats> Lista = new List<DashboardStats>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.UsersTenantStatsGet(UserID);
                while (oReader.Read())
                {
                    _Item = new DashboardStats();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;

        }

        public List<DashboardStats> AcsUserCountByTenantGet(int UserID)
        {
            DashboardStats _Item = default(DashboardStats);
            List<DashboardStats> Lista = new List<DashboardStats>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserCountByTenantGet(UserID);
                while (oReader.Read())
                {
                    _Item = new DashboardStats();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        DashboardStats PopulateFromReader(SqlDataReader dr)
        {
            DashboardStats Item = new DashboardStats();
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);

            if (Util.ColumnExists(dr, "AcsUserCount"))
                Item.AcsUserCount = Util.NullNumberToZero(dr["AcsUserCount"]);

            if (Util.ColumnExists(dr, "UserCount"))
                Item.UserCount = Util.NullNumberToZero(dr["UserCount"]);

            return Item;
        }
    }
}


