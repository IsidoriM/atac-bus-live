using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Command_DAL : DALBase
    {
        public Command_DAL()
        {
        }

        public SqlDataReader CommandGet(int CommandID, int PmlDeviceID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "CommandGet";

                oComm.Parameters.Add("@CommandID", SqlDbType.Int).Value = CommandID;
                oComm.Parameters.Add("@PmlDeviceID", SqlDbType.Int).Value = PmlDeviceID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int CommandAdd(int UserID, Command Item, ref int PmlDeviceID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "CommandAdd";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@CommandTypeID", SqlDbType.Int).Value = Item.CommandTypeID;
            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Item.CommandDeviceID;
            oComm.Parameters.Add("@Direct", SqlDbType.Bit).Value = Item.Direct;

            if (Item.CommandParams != null && Item.CommandParams.Length > 0)
                oComm.Parameters.Add("@CommandParams", SqlDbType.VarChar).Value = Item.CommandParams;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            SqlParameter oParamOutput2 = new SqlParameter("@PmlDeviceID", SqlDbType.Int);
            oParamOutput2.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput2);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                PmlDeviceID = int.Parse(oParamOutput2.Value.ToString());
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int CommandDel(int UserID, int CommandID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "CommandDel";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@CommandID", SqlDbType.Int).Value = CommandID;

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
