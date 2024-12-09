using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Emma_DAL : DALBase
    {
        public Emma_DAL()
        {
        }

        public int EmmaEventUpd(int StatusID, String TicketCode, bool Close)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "EmmaEventUpd";

            oComm.Parameters.Add("@StatusID", SqlDbType.Int).Value = StatusID;
            oComm.Parameters.Add("@TicketCode", SqlDbType.VarChar).Value = TicketCode;
            oComm.Parameters.Add("@Close", SqlDbType.VarChar).Value = Close;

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

        public SqlDataReader EmmaStatusInfoGet(int StatusID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "EmmaStatusInfoGet";
                oComm.Parameters.Add("@StatusID", SqlDbType.Int).Value = StatusID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader EmmaAlarmGet(int MultiAttribStateID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "EmmaAlarmGet";
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = MultiAttribStateID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader EmmaEventGet(int EmmaEventStatusID, bool EmmaEventClosed)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "EmmaEventGet";
                oComm.Parameters.Add("@EmmaEventStatusID", SqlDbType.Int).Value = EmmaEventStatusID;
                oComm.Parameters.Add("@EmmaEventClosed", SqlDbType.Bit).Value = EmmaEventClosed;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader EmmaSiteGet(int EmmaSiteSiteID, int EmmaSiteLocationID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "EmmaSiteGet";
                oComm.Parameters.Add("@EmmaSiteSiteID", SqlDbType.Int).Value = EmmaSiteSiteID;
                oComm.Parameters.Add("@EmmaSiteLocationID", SqlDbType.Int).Value = EmmaSiteLocationID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
