using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class ProcedureStepLog_BLL : BLLBase
    {
        private ProcedureStepLog_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public ProcedureStepLog_BLL()
        {
            ItemDAL = new ProcedureStepLog_DAL();
        }

        public List<ProcedureStepLog> ProcedureStepLogGet(  int ProcedureStepLogID,
                                                            int ProcedureStepLogProcedureLogID,
                                                            int ProcedureStepLogProcedureStepID)
        {
            ProcedureStepLog _Item = default(ProcedureStepLog);
            List<ProcedureStepLog> Lista = new List<ProcedureStepLog>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ProcedureStepLogGet(ProcedureStepLogID, ProcedureStepLogProcedureLogID, ProcedureStepLogProcedureStepID);
                while (oReader.Read())
                {
                    _Item = new ProcedureStepLog();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<ProcedureStepLog> ProcedureStepLogNewGet(int UserID, int TicketID, int ProcedureLogID)
        {
            ProcedureStepLog _Item = default(ProcedureStepLog);
            List<ProcedureStepLog> Lista = new List<ProcedureStepLog>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ProcedureStepLogNewGet(UserID, TicketID, ProcedureLogID);
                while (oReader.Read())
                {
                    _Item = new ProcedureStepLog();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public int ProcedureStepLogUpd(int UserID, ProcedureStepLog Item)
        {
            return ItemDAL.ProcedureStepLogUpd(UserID, Item);
        }

        ProcedureStepLog PopulateFromReader(SqlDataReader dr)
        {
            ProcedureStepLog Item = new ProcedureStepLog();
            Item.ProcedureStepLogID = Util.NullNumberToZero(dr["ProcedureStepLogID"]);
            Item.ProcedureStepLogChecked = Util.NullBooleanToFalse(dr["ProcedureStepLogChecked"]);
            Item.ProcedureStepLogProcedureLogID = Util.NullNumberToZero(dr["ProcedureStepLogProcedureLogID"]);
            Item.ProcedureStepLogRoleID = Util.NullNumberToZero(dr["ProcedureStepLogRoleID"]);
            Item.ProcedureStepLogProcedureStepID = Util.NullNumberToZero(dr["ProcedureStepLogProcedureStepID"]);
            Item.ProcedureStepLogUpdDate = Util.NullDateTimeToMin(dr["ProcedureStepLogUpdDate"]);
            Item.ProcedureStepLogUserID = Util.NullNumberToZero(dr["ProcedureStepLogUserID"]);
            Item.ProcedureStepLogDescr = Util.NullStringToEmpty(dr["ProcedureStepLogDescr"]);
            return Item;
        }
    }
}
