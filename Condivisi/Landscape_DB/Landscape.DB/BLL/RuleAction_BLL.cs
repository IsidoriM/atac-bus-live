using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class RuleAction_BLL : BLLBase
    {
        private RuleAction_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public RuleAction_BLL()
        {
            ItemDAL = new RuleAction_DAL();
        }

        public List<RuleAction> RuleActionGet(int RuleActionID, int RuleActionRuleID)
        {
            RuleAction _Item = default(RuleAction);
            List<RuleAction> Lista = new List<RuleAction>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RuleActionGet(RuleActionID, RuleActionRuleID);
                while (oReader.Read())
                {
                    _Item = new RuleAction();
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

        public int RuleActionUpd(RuleAction Item)
        {
            return ItemDAL.RuleActionUpd(Item);
        }

        public int RuleActionDel(int RuleActionID)
        {
            return ItemDAL.RuleActionDel(RuleActionID);
        }

        RuleAction PopulateFromReader(SqlDataReader dr)
        {
            RuleAction Item = new RuleAction();
            Item.RuleActionID = Util.NullNumberToZero(dr["RuleActionID"]);

            Item.RuleActionRuleID = Util.NullNumberToZero(dr["RuleActionID"]);
            Item.RuleActionDeviceID = Util.NullNumberToZero(dr["RuleActionDeviceID"]);
            Item.RuleActionRuleActionTypeID = Util.NullNumberToZero(dr["RuleActionRuleActionTypeID"]);
            Item.RuleActionAttribID = Util.NullNumberToZero(dr["RuleActionAttribID"]);
            Item.RuleActionMultiAttribStateID = Util.NullNumberToZero(dr["RuleActionMultiAttribStateID"]);
            Item.RuleActionCommandTypeID = Util.NullNumberToZero(dr["RuleActionCommandTypeID"]);
            Item.RuleActionCommandParams = Util.NullStringToEmpty(dr["RuleActionCommandParams"]);
            Item.RuleActionValueInteger = Util.NullNumberToZero(dr["RuleActionValueInteger"]);
            Item.RuleActionValueDecimal = Util.NullNumberToZero(dr["RuleActionValueDecimal"]);
            Item.RuleActionValueVarchar = Util.NullStringToEmpty(dr["RuleActionValueVarchar"]);
            return Item;
        }
    }
}
