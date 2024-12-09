using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class ProcedureStepLog_DAL : DALBase
    {
        public ProcedureStepLog_DAL()
        {
        }

        public SqlDataReader ProcedureStepLogGet(int ProcedureStepLogID,
                                                int ProcedureStepLogProcedureLogID,
                                                int ProcedureStepLogProcedureStepID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ProcedureStepLogGet";
                oComm.Parameters.Add("@ProcedureStepLogID", SqlDbType.Int).Value = ProcedureStepLogID;
                oComm.Parameters.Add("@ProcedureStepLogProcedureLogID", SqlDbType.Int).Value = ProcedureStepLogProcedureLogID;
                oComm.Parameters.Add("@ProcedureStepLogProcedureStepID", SqlDbType.Int).Value = ProcedureStepLogProcedureStepID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader ProcedureStepLogNewGet(int UserID, int TicketID, int ProcedureLogID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ProcedureStepLogNewGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

                if (TicketID > 0)
                    oComm.Parameters.Add("@TicketID", SqlDbType.Int).Value = TicketID;

                if (ProcedureLogID > 0)
                    oComm.Parameters.Add("@ProcedureLogID", SqlDbType.Int).Value = ProcedureLogID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int ProcedureStepLogUpd(int UserID, ProcedureStepLog Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ProcedureStepLogUpd";
            
            oComm.Parameters.Add("@ProcedureStepLogID", SqlDbType.Int).Value = Item.ProcedureStepLogID;
            oComm.Parameters.Add("@ProcedureStepLogUserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@ProcedureStepLogChecked", SqlDbType.Bit).Value = Item.ProcedureStepLogChecked;
            oComm.Parameters.Add("@ProcedureStepLogComment", SqlDbType.VarChar).Value = Item.ProcedureStepLogComment;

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
