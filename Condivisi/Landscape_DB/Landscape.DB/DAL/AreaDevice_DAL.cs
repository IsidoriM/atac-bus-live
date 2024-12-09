using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class AreaDevice_DAL : DALBase
    {
        public AreaDevice_DAL()
        {
        }

        public SqlDataReader AreaDeviceGet(int AreaDeviceID, int PageNumber, int PageSize, String AreaName, String DeviceName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AreaDeviceGet";
                oComm.Parameters.Add("@AreaDeviceID", SqlDbType.Int).Value = AreaDeviceID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@AreaName", SqlDbType.VarChar).Value = AreaName;
                oComm.Parameters.Add("@DeviceName", SqlDbType.VarChar).Value = DeviceName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AreaDeviceUpd(AreaDevice Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AreaDeviceUpd";

            oComm.Parameters.Add("@AreaDeviceID", SqlDbType.Int).Value = Item.AreaDeviceID;
            oComm.Parameters.Add("@AreaDeviceAreaID", SqlDbType.Int).Value = Item.AreaDeviceAreaID;
            oComm.Parameters.Add("@AreaDeviceDeviceID", SqlDbType.Int).Value = Item.AreaDeviceDeviceID;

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

        public int AreaDeviceDel(int AreaDeviceID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AreaDeviceDel";

            oComm.Parameters.Add("@AreaDeviceID", SqlDbType.Int).Value = AreaDeviceID;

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
