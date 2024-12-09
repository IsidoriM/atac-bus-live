using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Stream_DAL : DALBase
    {
        public Stream_DAL()
        {
        }

        public int StreamClean()
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StreamClean";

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

        public SqlDataReader StreamDestGet(int CamDeviceID, int ViewID, int DispatcherDeviceID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StreamDestGet";
            oComm.Parameters.Add("@CamDeviceID", SqlDbType.Int).Value = CamDeviceID;
            oComm.Parameters.Add("@ViewID", SqlDbType.Int).Value = ViewID;
            oComm.Parameters.Add("@DispatcherDeviceID", SqlDbType.Int).Value = DispatcherDeviceID;

            try
            {
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader StreamPmlDestGet(int PmlDeviceID)
        {
            SqlCommand oComm = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StreamPmlDestGet";
                oComm.Parameters.Add("@PmlDeviceID", SqlDbType.Int).Value = PmlDeviceID;

                try
                {
                    return oComm.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public SqlDataReader StreamAlive(CamAlive Alive, out SqlParameter Result)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StreamAlive";

            oComm.Parameters.Add("@CamDeviceID", SqlDbType.Int).Value = Alive.CamDeviceID;
            oComm.Parameters.Add("@ViewID", SqlDbType.Int).Value = Alive.ViewID;
            oComm.Parameters.Add("@ClientID", SqlDbType.VarChar).Value = Alive.ClientID;
            oComm.Parameters.Add("@Playback", SqlDbType.Bit).Value = Alive.Playback;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);
            Result = oParamOutput;

            oComm.Transaction = DAL_Tran;

            try
            {
                return oComm.ExecuteReader();
                //return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
