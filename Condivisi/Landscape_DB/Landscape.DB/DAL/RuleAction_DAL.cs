using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class RuleAction_DAL : DALBase
    {
        public RuleAction_DAL()
        {
        }

        public SqlDataReader RuleActionGet(int RuleActionID, int RuleActionRuleID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "RuleActionGet";
                oComm.Parameters.Add("@RuleActionID", SqlDbType.Int).Value = RuleActionID;
                oComm.Parameters.Add("@RuleActionRuleID", SqlDbType.Int).Value = RuleActionRuleID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int RuleActionUpd(RuleAction Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RuleActionUpd";

            if (Item.RuleActionID>0)
                oComm.Parameters.Add("@RuleActionID", SqlDbType.Int).Value = Item.RuleActionID;
            
            oComm.Parameters.Add("@RuleActionRuleID", SqlDbType.Int).Value = Item.RuleActionRuleID;
            oComm.Parameters.Add("@RuleActionDeviceID", SqlDbType.Int).Value = Item.RuleActionDeviceID;
            oComm.Parameters.Add("@RuleActionAttribID", SqlDbType.Int).Value = Item.RuleActionAttribID;
            oComm.Parameters.Add("@RuleActionRuleActionTypeID", SqlDbType.Int).Value = Item.RuleActionRuleActionTypeID;
            oComm.Parameters.Add("@RuleActionMultiAttribStateID", SqlDbType.Int).Value = Item.RuleActionMultiAttribStateID;
            oComm.Parameters.Add("@RuleActionCommandTypeID", SqlDbType.Int).Value = Item.RuleActionCommandTypeID;
            oComm.Parameters.Add("@RuleActionCommandParams", SqlDbType.VarChar).Value = Item.RuleActionCommandParams;
            oComm.Parameters.Add("@RuleActionValueInteger", SqlDbType.Int).Value = Item.RuleActionValueInteger;
            oComm.Parameters.Add("@RuleActionValueDecimal", SqlDbType.Decimal).Value = Item.RuleActionValueDecimal;
            oComm.Parameters.Add("@RuleActionValueVarchar", SqlDbType.VarChar).Value = Item.RuleActionValueVarchar;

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

        public int RuleActionDel(int RuleActionID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RuleActionDel";
            oComm.Parameters.Add("@RuleActionID", SqlDbType.Int).Value = RuleActionID;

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
