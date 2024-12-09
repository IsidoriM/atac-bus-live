using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class SkedAction_DAL : DALBase
    {
        public SkedAction_DAL()
        {
        }

        public SqlDataReader SkedActionGet(int SkedActionID, int SkedActionJobID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SkedActionGet";
                oComm.Parameters.Add("@SkedActionID", SqlDbType.Int).Value = SkedActionID;
                oComm.Parameters.Add("@SkedActionJobID", SqlDbType.Int).Value = SkedActionJobID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int SkedActionUpd(SkedAction Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedActionUpd";

            if (Item.SkedActionID > 0)
                oComm.Parameters.Add("@SkedActionID", SqlDbType.Int).Value = Item.SkedActionID;

            oComm.Parameters.Add("@SkedActionDescr", SqlDbType.VarChar).Value = Item.SkedActionDescr;
            oComm.Parameters.Add("@SkedActionJobID", SqlDbType.Int).Value = Item.SkedActionJobID;
            oComm.Parameters.Add("@SkedActionDeviceID", SqlDbType.Int).Value = Item.SkedActionDeviceID;
            oComm.Parameters.Add("@SkedActionCommandTypeID", SqlDbType.Int).Value = Item.SkedActionCommandTypeID;
            oComm.Parameters.Add("@SkedActionCommandParams", SqlDbType.VarChar).Value = Item.SkedActionCommandParams;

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

        public int SkedActionDel(int SkedActionID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedActionDel";
            oComm.Parameters.Add("@SkedActionID", SqlDbType.Int).Value = SkedActionID;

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
