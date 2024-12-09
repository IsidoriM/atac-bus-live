using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class ProcedureLog_DAL : DALBase
    {
        public ProcedureLog_DAL()
        {
        }

        public SqlDataReader ProcedureLogGet(int ProcedureLogID, int ProcedureStepLogID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ProcedureLogGet";
                oComm.Parameters.Add("@ProcedureLogID", SqlDbType.Int).Value = ProcedureLogID;
                oComm.Parameters.Add("@ProcedureStepLogID", SqlDbType.Int).Value = ProcedureStepLogID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader ProcedureLogNewGet(int UserID, int TicketID, int DeviceID, int MultiAttribStateID, DateTime? StatusUpdate)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ProcedureLogNewGet";
                oComm.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID;

                if (TicketID > 0)
                    oComm.Parameters.Add("@TicketID", SqlDbType.Int).Value = TicketID;

                if (DeviceID > 0)
                    oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;

                if (MultiAttribStateID > 0)
                    oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = MultiAttribStateID;

                if (StatusUpdate != null)
                    oComm.Parameters.Add("@StatusUpdate", SqlDbType.DateTime).Value = StatusUpdate;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int ProcedureLogUpd(ProcedureLog Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ProcedureLogUpd";

            oComm.Parameters.Add("@ProcedureLogID", SqlDbType.Int).Value = Item.ProcedureLogID;
            oComm.Parameters.Add("@ProcedureLogProcedureID", SqlDbType.Int).Value = Item.ProcedureLogProcedureID;
            oComm.Parameters.Add("@ProcedureLogProcedureStatusID", SqlDbType.Int).Value = Item.ProcedureLogProcedureStatusID;
            oComm.Parameters.Add("@ProcedureLogUpdUserID", SqlDbType.Int).Value = Item.ProcedureLogUpdUserID;
            oComm.Parameters.Add("@ProcedureLogTicketID", SqlDbType.Int).Value = Item.ProcedureLogTicketID;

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
