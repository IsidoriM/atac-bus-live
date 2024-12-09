using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class RuleCondition_DAL : DALBase
    {
        public RuleCondition_DAL()
        {
        }

        public SqlDataReader RuleConditionGet(int RuleConditionID, int RuleConditionRuleID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "RuleConditionGet";
                oComm.Parameters.Add("@RuleConditionID", SqlDbType.Int).Value = RuleConditionID;
                oComm.Parameters.Add("@RuleConditionRuleID", SqlDbType.Int).Value = RuleConditionRuleID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int RuleConditionUpd(RuleCondition Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RuleConditionUpd";

            if (Item.RuleConditionID>0)
                oComm.Parameters.Add("@RuleConditionID", SqlDbType.Int).Value = Item.RuleConditionID;
            
            oComm.Parameters.Add("@RuleConditionRuleConditionTypeID", SqlDbType.Int).Value = Item.RuleConditionRuleConditionTypeID;
            oComm.Parameters.Add("@RuleConditionRuleID", SqlDbType.Int).Value = Item.RuleConditionRuleID;
            oComm.Parameters.Add("@RuleConditionDeviceID", SqlDbType.Int).Value = Item.RuleConditionDeviceID;
            oComm.Parameters.Add("@RuleConditionAttribID", SqlDbType.Int).Value = Item.RuleConditionAttribID;
            oComm.Parameters.Add("@RuleConditionMultiAttribStateID", SqlDbType.Int).Value = Item.RuleConditionMultiAttribStateID;
            oComm.Parameters.Add("@RuleConditionIntValue", SqlDbType.Int).Value = Item.RuleConditionIntValue;
            oComm.Parameters.Add("@RuleConditionIntMin", SqlDbType.Int).Value = Item.RuleConditionIntMin;
            oComm.Parameters.Add("@RuleConditionIntMax", SqlDbType.Int).Value = Item.RuleConditionIntMax;
            oComm.Parameters.Add("@RuleConditionDecimalValue", SqlDbType.Decimal).Value = Item.RuleConditionDecimalValue;
            oComm.Parameters.Add("@RuleConditionDecimalMin", SqlDbType.Decimal).Value = Item.RuleConditionDecimalMin;
            oComm.Parameters.Add("@RuleConditionDecimalMax", SqlDbType.Decimal).Value = Item.RuleConditionDecimalMax;
            oComm.Parameters.Add("@RuleConditionVarcharValue", SqlDbType.VarChar).Value = Item.RuleConditionVarcharValue;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int RuleConditionDel(int RuleConditionID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RuleConditionDel";
            oComm.Parameters.Add("@RuleConditionID", SqlDbType.Int).Value = RuleConditionID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
