using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class ProcedureLog_BLL : BLLBase
    {
        private ProcedureLog_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public ProcedureLog_BLL()
        {
            ItemDAL = new ProcedureLog_DAL();
        }

        public List<ProcedureLog> ProcedureLogGet(int ProcedureLogID, int ProcedureStepLogID)
        {
            ProcedureLog _Item = default(ProcedureLog);
            List<ProcedureLog> Lista = new List<ProcedureLog>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ProcedureLogGet(ProcedureLogID, ProcedureStepLogID);
                while (oReader.Read())
                {
                    _Item = new ProcedureLog();
                    _Item = PopulateFromReaderExt(oReader);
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

        public List<ProcedureLog> ProcedureLogNewGet(int UserID, int TicketID, int DeviceID, int MultiAttribStateID, DateTime? StatusUpdate)
        {
            ProcedureLog _Item = default(ProcedureLog);
            List<ProcedureLog> Lista = new List<ProcedureLog>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ProcedureLogNewGet(UserID, TicketID, DeviceID, MultiAttribStateID, StatusUpdate);

                while (oReader.Read())
                {
                    _Item = new ProcedureLog();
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

        public int ProcedureLogUpd(ProcedureLog Item)
        {
            return ItemDAL.ProcedureLogUpd(Item);
        }

        ProcedureLog PopulateFromReaderExt(SqlDataReader dr)
        {
            ProcedureLog Item = new ProcedureLog();
            Item.ProcedureLogID = Util.NullNumberToZero(dr["ProcedureLogID"]);
            Item.ProcedureLogProcedureID = Util.NullNumberToZero(dr["ProcedureLogProcedureID"]);
            Item.ProcedureLogProcedureStatusID = Util.NullNumberToZero(dr["ProcedureLogProcedureStatusID"]);
            Item.ProcedureLogUpdUserID = Util.NullNumberToZero(dr["ProcedureLogUpdUserID"]);
            Item.ProcedureLogTicketID = Util.NullNumberToZero(dr["ProcedureLogTicketID"]);
            Item.ProcedureLogUpdDate = Util.NullDateTimeToMin(dr["ProcedureLogUpdDate"]);

            Item.ProcedureName = Util.NullStringToEmpty(dr["ProcedureName"]);
            Item.ProcedureDescr = Util.NullStringToEmpty(dr["ProcedureDescr"]);
            Item.ProcedureStatusName = Util.NullStringToEmpty(dr["ProcedureStatusName"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.UserName = Util.NullStringToEmpty(dr["UserName"]);
            Item.UserGivenName = Util.NullStringToEmpty(dr["UserGivenName"]);
            Item.UserSurname = Util.NullStringToEmpty(dr["UserSurname"]);
            Item.UserEmail = Util.NullStringToEmpty(dr["UserEmail"]);
            Item.UserPhone = Util.NullStringToEmpty(dr["UserPhone"]);
            Item.UserCompany = Util.NullStringToEmpty(dr["UserCompany"]);
            return Item;
        }

        ProcedureLog PopulateFromReader(SqlDataReader dr)
        {
            ProcedureLog Item = new ProcedureLog();
            Item.ProcedureLogID = Util.NullNumberToZero(dr["ProcedureLogID"]);
            Item.ProcedureLogProcedureID = Util.NullNumberToZero(dr["ProcedureLogProcedureID"]);
            Item.ProcedureLogProcedureStatusID = Util.NullNumberToZero(dr["ProcedureLogProcedureStatusID"]);
            Item.ProcedureLogUpdUserID = Util.NullNumberToZero(dr["ProcedureLogUpdUserID"]);
            Item.ProcedureLogTicketID = Util.NullNumberToZero(dr["ProcedureLogTicketID"]);
            Item.ProcedureLogUpdDate = Util.NullDateTimeToMin(dr["ProcedureLogUpdDate"]);

            if (Util.ColumnExists(dr, "ProcedureMandatory"))
                Item.ProcedureMandatory = Util.NullBooleanToFalse(dr["ProcedureMandatory"]);

            return Item;
        }
    }
}
