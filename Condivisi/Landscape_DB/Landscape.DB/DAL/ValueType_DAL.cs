using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class ValueType_DAL : DALBase
    {
        public ValueType_DAL()
        {
        }

        public SqlDataReader ValueTypeGet(int ValueTypeID, int PageNumber, int PageSize, String ValueTypeName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ValueTypeGet";
                oComm.Parameters.Add("@ValueTypeID", SqlDbType.Int).Value = ValueTypeID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@ValueTypeName", SqlDbType.VarChar).Value = ValueTypeName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int ValueTypeUpd(DML.ValueType Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ValueTypeUpd";

            oComm.Parameters.Add("@ValueTypeID", SqlDbType.Int).Value = Item.ValueTypeID;
            oComm.Parameters.Add("@ValueTypeName", SqlDbType.VarChar).Value = Item.ValueTypeName;
            oComm.Parameters.Add("@ValueTypeDescr", SqlDbType.VarChar).Value = Item.ValueTypeDescr;
            oComm.Parameters.Add("@ValueTypeFormat", SqlDbType.VarChar).Value = Item.ValueTypeFormat;
            oComm.Parameters.Add("@ValueTypeSymbol", SqlDbType.VarChar).Value = Item.ValueTypeSymbol;
            oComm.Parameters.Add("@ValueTypeDataTypeID", SqlDbType.Int).Value = Item.ValueTypeDataTypeID;
            oComm.Parameters.Add("@ValueTypeRegEx", SqlDbType.VarChar).Value = Item.ValueTypeRegEx;
            oComm.Parameters.Add("@ValueTypeTrue", SqlDbType.VarChar).Value = Item.ValueTypeTrue;
            oComm.Parameters.Add("@ValueTypeFalse", SqlDbType.VarChar).Value = Item.ValueTypeFalse;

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

        public int ValueTypeDel(int ValueTypeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ValueTypeDel";
            oComm.Parameters.Add("@ValueTypeID", SqlDbType.Int).Value = ValueTypeID;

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
