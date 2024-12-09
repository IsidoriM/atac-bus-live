using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class RuleCondition_BLL : BLLBase
    {
        private RuleCondition_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public RuleCondition_BLL()
        {
            ItemDAL = new RuleCondition_DAL();
        }

        public List<RuleCondition> RuleConditionGet(int RuleConditionID, int RuleConditionRuleID)
        {
            RuleCondition _Item = default(RuleCondition);
            List<RuleCondition> Lista = new List<RuleCondition>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RuleConditionGet(RuleConditionID, RuleConditionRuleID);
                while (oReader.Read())
                {
                    _Item = new RuleCondition();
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

        public int RuleConditionUpd(RuleCondition Item)
        {
            return ItemDAL.RuleConditionUpd(Item);
        }

        public int RuleConditionDel(int RuleConditionID)
        {
            return ItemDAL.RuleConditionDel(RuleConditionID);
        }

        RuleCondition PopulateFromReader(SqlDataReader dr)
        {
            RuleCondition Item = new RuleCondition();
            Item.RuleConditionID = Util.NullNumberToZero(dr["RuleConditionID"]);
            Item.RuleConditionRuleConditionTypeID = Util.NullNumberToZero(dr["RuleConditionRuleConditionTypeID"]);
            Item.RuleConditionRuleID = Util.NullNumberToZero(dr["RuleConditionRuleID"]);
            Item.RuleConditionDeviceID = Util.NullNumberToZero(dr["RuleConditionDeviceID"]);
            Item.RuleConditionAttribID = Util.NullNumberToZero(dr["RuleConditionAttribID"]);
            Item.RuleConditionMultiAttribStateID = Util.NullNumberToZero(dr["RuleConditionMultiAttribStateID"]);
            Item.RuleConditionIntValue = Util.NullNumberToZero(dr["RuleConditionIntValue"]);
            Item.RuleConditionIntMin = Util.NullNumberToZero(dr["RuleConditionIntMin"]);
            Item.RuleConditionIntMax = Util.NullNumberToZero(dr["RuleConditionIntMax"]);
            Item.RuleConditionDecimalValue = Util.NullDecimalToZero(dr["RuleConditionDecimalValue"]);
            Item.RuleConditionDecimalMin = Util.NullDecimalToZero(dr["RuleConditionDecimalMin"]);
            Item.RuleConditionDecimalMax = Util.NullDecimalToZero(dr["RuleConditionDecimalMax"]);
            Item.RuleConditionVarcharValue = Util.NullStringToEmpty(dr["RuleConditionVarcharValue"]);
            Item.ValueTypeDataTypeID = Util.NullNumberToZero(dr["ValueTypeDataTypeID"]);
            Item.DeviceDeviceModelID = Util.NullNumberToZero(dr["DeviceDeviceModelID"]);
            return Item;
        }
    }
}
