using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsGateGroupDevice_DAL : DALBase
    {
        public AcsGateGroupDevice_DAL()
        {
        }

        public SqlDataReader AcsGateGroupDeviceGet(int AcsGateGroupDeviceID, int DeviceID, int AcsGateGroupID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsGateGroupDeviceGet";
                oComm.Parameters.Add("@AcsGateGroupDeviceID", SqlDbType.Int).Value = AcsGateGroupDeviceID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
                oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = AcsGateGroupID;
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

        public int AcsGateGroupDeviceUpd(int TenantID, AcsGateGroupDevice Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsGateGroupDeviceUpd";

            if (Item.AcsGateGroupDeviceID > 0)
                oComm.Parameters.Add("@AcsGateGroupDeviceID", SqlDbType.Int).Value = Item.AcsGateGroupDeviceID;

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Item.DeviceID;
            oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = Item.AcsGateGroupID;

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

        public int AcsGateGroupDeviceDel(int TenantID, int AcsGateGroupDeviceID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsGateGroupDeviceDel";
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsGateGroupDeviceID", SqlDbType.Int).Value = AcsGateGroupDeviceID;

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
