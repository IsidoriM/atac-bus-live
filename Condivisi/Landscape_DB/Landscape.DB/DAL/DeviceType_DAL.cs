using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class DeviceType_DAL : DALBase
    {
        public DeviceType_DAL()
        {
        }

        public SqlDataReader DeviceTypeGet(int DeviceTypeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DeviceTypeGet";
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = DeviceTypeID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@DeviceTypeName", SqlDbType.VarChar).Value = DeviceTypeName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader StatValueDeviceTypeGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatValueDeviceTypeGet";
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int DeviceTypeUpd(DeviceType Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceTypeUpd";

            oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = Item.DeviceTypeID;
            oComm.Parameters.Add("@DeviceTypeName", SqlDbType.VarChar).Value = Item.DeviceTypeName;
            oComm.Parameters.Add("@DeviceTypeDescr", SqlDbType.VarChar).Value = Item.DeviceTypeDescr;

            if (Item.DeviceTypeIconID>0)
                oComm.Parameters.Add("@DeviceTypeIconID", SqlDbType.Int).Value = Item.DeviceTypeIconID;

            if (Item.DeviceTypeImgIconID > 0)
                oComm.Parameters.Add("@DeviceTypeImgIconID", SqlDbType.Int).Value = Item.DeviceTypeImgIconID;

            oComm.Parameters.Add("@DeviceTypeDeviceClassID", SqlDbType.Int).Value = Item.DeviceTypeDeviceClassID;
            oComm.Parameters.Add("@DevicePageUrl", SqlDbType.VarChar).Value = Item.DevicePageUrl;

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

        public int DeviceTypeDel(int DeviceTypeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceTypeDel";

            oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = DeviceTypeID;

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
