using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Rule_DAL : DALBase
    {
        public Rule_DAL()
        {
        }

        public SqlDataReader RuleGet(int RuleID, int RuleSiteID, int PageNumber, int PageSize, String RuleName,int tenantId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "RuleGet";
                oComm.Parameters.Add("@RuleID", SqlDbType.Int).Value = RuleID;
                oComm.Parameters.Add("@RuleSiteID", SqlDbType.Int).Value = RuleSiteID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@RuleName", SqlDbType.VarChar).Value = RuleName;
                oComm.Parameters.Add("@TenantId", SqlDbType.Int).Value = tenantId;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int RuleUpd(DML.Rule Item, int TenantID)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RuleUpd";

            oComm.Parameters.Add("@RuleID", SqlDbType.Int).Value = Item.RuleID;
            oComm.Parameters.Add("@RuleSiteID", SqlDbType.Int).Value = Item.RuleSiteID;
            oComm.Parameters.Add("@RuleName", SqlDbType.VarChar).Value = Item.RuleName;
            oComm.Parameters.Add("@RuleDescr", SqlDbType.VarChar).Value = Item.RuleDescr;
            oComm.Parameters.Add("@RuleEnabled", SqlDbType.Bit).Value = Item.RuleEnabled;
            oComm.Parameters.Add("@RuleIsOR", SqlDbType.Bit).Value = Item.RuleIsOR;
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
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

        public int RuleIsOrUpd(int RuleID, bool RuleIsOR)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RuleIsOrUpd";

            oComm.Parameters.Add("@RuleID", SqlDbType.Int).Value = RuleID;
            oComm.Parameters.Add("@RuleIsOR", SqlDbType.Bit).Value = RuleIsOR;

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

        public int RuleDel(int RuleID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RuleDel";
            oComm.Parameters.Add("@RuleID", SqlDbType.Int).Value = RuleID;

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
