using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class RuleConditionType_BLL : BLLBase
    {
        private RuleConditionType_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public RuleConditionType_BLL()
        {
            ItemDAL = new RuleConditionType_DAL();
        }

        public List<RuleConditionType> RuleConditionTypeGet(int RuleConditionTypeID, int RuleConditionTypeDataTypeID)
        {
            RuleConditionType _Item = default(RuleConditionType);
            List<RuleConditionType> Lista = new List<RuleConditionType>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RuleConditionTypeGet(RuleConditionTypeID, RuleConditionTypeDataTypeID);
                while (oReader.Read())
                {
                    _Item = new RuleConditionType();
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

        RuleConditionType PopulateFromReader(SqlDataReader dr)
        {
            RuleConditionType Item = new RuleConditionType();
            Item.RuleConditionTypeID = Util.NullNumberToZero(dr["RuleConditionTypeID"]);
            Item.RuleConditionTypeName = Util.NullStringToEmpty(dr["RuleConditionTypeName"]);
            Item.RuleConditionTypeDescr = Util.NullStringToEmpty(dr["RuleConditionTypeDescr"]);
            Item.RuleConditionTypeDataTypeID = Util.NullNumberToZero(dr["RuleConditionTypeDataTypeID"]);
            return Item;
        }
    }
}
