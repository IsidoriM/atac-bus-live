using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Rule_BLL : BLLBase
    {
        private Rule_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Rule_BLL()
        {
            ItemDAL = new Rule_DAL();
        }

        public List<DML.Rule> RuleGet(int RuleID, int RuleSiteID, int PageNumber, int PageSize, String RuleName, int tenantId)
        {
            DML.Rule _Item = default(DML.Rule);
            List<DML.Rule> Lista = new List<DML.Rule>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RuleGet(RuleID, RuleSiteID, PageNumber, PageSize, RuleName, tenantId);
                while (oReader.Read())
                {
                    _Item = new DML.Rule();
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

        public int RuleUpd(DML.Rule Item,int TenantID)
        {
            return ItemDAL.RuleUpd(Item, TenantID);
        }

        public int RuleIsOrUpd(int RuleID, bool RuleIsOR)
        {
            return ItemDAL.RuleIsOrUpd(RuleID, RuleIsOR);
        }

        public int RuleDel(int RuleID)
        {
            return ItemDAL.RuleDel(RuleID);
        }

        DML.Rule PopulateFromReader(SqlDataReader dr)
        {
            DML.Rule Item = new DML.Rule();
            Item.RuleID = Util.NullNumberToZero(dr["RuleID"]);
            Item.RuleSiteID = Util.NullNumberToZero(dr["RuleSiteID"]);
            Item.RuleName = Util.NullStringToEmpty(dr["RuleName"]);
            Item.RuleDescr = Util.NullStringToEmpty(dr["RuleDescr"]);
            Item.RuleEnabled = Util.NullBooleanToFalse(dr["RuleEnabled"]);
            Item.RuleIsOR = Util.NullBooleanToFalse(dr["RuleIsOR"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
