using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class RuleConditionType_DAL : DALBase
    {
        public RuleConditionType_DAL()
        {
        }

        public SqlDataReader RuleConditionTypeGet(int RuleConditionTypeID, int RuleConditionTypeDataTypeID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "RuleConditionTypeGet";
                oComm.Parameters.Add("@RuleConditionTypeID", SqlDbType.Int).Value = RuleConditionTypeID;
                oComm.Parameters.Add("@RuleConditionTypeDataTypeID", SqlDbType.Int).Value = RuleConditionTypeDataTypeID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
      
    }

}
