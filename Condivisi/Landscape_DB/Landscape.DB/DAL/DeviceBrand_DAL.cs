using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class DeviceBrand_DAL : DALBase
    {
        public DeviceBrand_DAL()
        {
        }

        public SqlDataReader DeviceBrandGet(int DeviceBrandID, int PageNumber, int PageSize, String DeviceBrandName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DeviceBrandGet";
                oComm.Parameters.Add("@DeviceBrandID", SqlDbType.Int).Value = DeviceBrandID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@DeviceBrandName", SqlDbType.VarChar).Value = DeviceBrandName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int DeviceBrandUpd(DeviceBrand Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceBrandUpd";

            oComm.Parameters.Add("@DeviceBrandID", SqlDbType.Int).Value = Item.DeviceBrandID;
            oComm.Parameters.Add("@DeviceBrandName", SqlDbType.VarChar).Value = Item.DeviceBrandName;
            oComm.Parameters.Add("@DeviceBrandDescr", SqlDbType.VarChar).Value = Item.DeviceBrandDescr;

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

        public int DeviceBrandDel(int DeviceBrandID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceBrandDel";
            oComm.Parameters.Add("@DeviceBrandID", SqlDbType.Int).Value = DeviceBrandID;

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
