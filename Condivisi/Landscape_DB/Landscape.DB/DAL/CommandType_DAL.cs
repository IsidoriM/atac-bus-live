using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class CommandType_DAL : DALBase
    {
        public CommandType_DAL()
        {
        }

        public SqlDataReader CommandTypeGet(int CommandTypeID, int PageNumber, int PageSize, String CommandTypeName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "CommandTypeGet";
                oComm.Parameters.Add("@CommandTypeID", SqlDbType.Int).Value = CommandTypeID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@CommandTypeName", SqlDbType.VarChar).Value = CommandTypeName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int CommandTypeUpd(DML.CommandType Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "CommandTypeUpd";

            oComm.Parameters.Add("@CommandTypeID", SqlDbType.Int).Value = Item.CommandTypeID;
            oComm.Parameters.Add("@CommandTypeName", SqlDbType.VarChar).Value = Item.CommandTypeName;
            oComm.Parameters.Add("@CommandTypeDescr", SqlDbType.VarChar).Value = Item.CommandTypeDescr;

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

        public int CommandTypeDel(int CommandTypeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "CommandTypeDel";

            oComm.Parameters.Add("@CommandTypeID", SqlDbType.Int).Value = CommandTypeID;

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
