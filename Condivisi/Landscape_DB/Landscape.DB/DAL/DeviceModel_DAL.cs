using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class DeviceModel_DAL : DALBase
    {
        public DeviceModel_DAL()
        {
        }

        public SqlDataReader DeviceModelGet(int DeviceModelID, int PageNumber, int PageSize, String DeviceModelName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DeviceModelGet";
                oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = DeviceModelID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@DeviceModelName", SqlDbType.VarChar).Value = DeviceModelName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader StatValueDeviceModelGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatValueDeviceModelGet";
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int DeviceModelUpd(DeviceModel Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceModelUpd";

            oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = Item.DeviceModelID;
            oComm.Parameters.Add("@DeviceModelName", SqlDbType.VarChar).Value = Item.DeviceModelName;
            oComm.Parameters.Add("@DeviceModelDescr", SqlDbType.VarChar).Value = Item.DeviceModelDescr;
            oComm.Parameters.Add("@DeviceModelDeviceTypeID", SqlDbType.Int).Value = Item.DeviceModelDeviceTypeID;
            oComm.Parameters.Add("@DeviceModelDeviceBrandID", SqlDbType.Int).Value = Item.DeviceModelDeviceBrandID;

            if (Item.DeviceModelImgIconID>0)
                oComm.Parameters.Add("@DeviceModelImgIconID", SqlDbType.Int).Value = Item.DeviceModelImgIconID;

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

        public int DeviceModelDel(int DeviceModelID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceModelDel";

            oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = DeviceModelID;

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
