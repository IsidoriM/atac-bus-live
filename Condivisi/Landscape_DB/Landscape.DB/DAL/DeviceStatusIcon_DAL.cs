using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class DeviceStatusIcon_DAL : DALBase
    {
        public DeviceStatusIcon_DAL()
        {
        }

        public SqlDataReader DeviceStatusIconGet(int DeviceStatusIconID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DeviceStatusIconGet";
                oComm.Parameters.Add("@DeviceStatusIconID", SqlDbType.Int).Value = DeviceStatusIconID;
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


        public int DeviceStatusIconUpd(DeviceStatusIcon Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceStatusIconUpd";

            oComm.Parameters.Add("@DeviceStatusIconID", SqlDbType.Int).Value = Item.DeviceStatusIconID;
            oComm.Parameters.Add("@DeviceStatusIconDeviceTypeID", SqlDbType.Int).Value = Item.DeviceStatusIconDeviceTypeID;
            oComm.Parameters.Add("@DeviceStatusIconMultiAttribStateID", SqlDbType.Int).Value = Item.DeviceStatusIconMultiAttribStateID;
            oComm.Parameters.Add("@DeviceStatusIconIconID", SqlDbType.Int).Value = Item.DeviceStatusIconIconID;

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

        public int DeviceStatusIconDel(int DeviceStatusIconID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceStatusIconDel";

            oComm.Parameters.Add("@DeviceStatusIconID", SqlDbType.Int).Value = DeviceStatusIconID;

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
