using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Procedure_BLL : BLLBase
    {
        private Procedure_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Procedure_BLL()
        {
            ItemDAL = new Procedure_DAL();
        }

        public List<Procedure> ProcedureGet(int ProcedureID,
                                            String ProcedureName,
                                            String ProcedureDescr,
                                            int ProcedureDeviceID,
                                            int ProcedureDeviceTypeID,
                                            int ProcedureDeviceModelID,
                                            int ProcedureMultiAttribStateID,
                                            int PageNumber,
                                            int PageSize)
        {
            Procedure _Item = default(Procedure);
            List<Procedure> Lista = new List<Procedure>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ProcedureGet( ProcedureID,
                                                ProcedureName,
                                                ProcedureDescr,
                                                ProcedureDeviceID,
                                                ProcedureDeviceTypeID,
                                                ProcedureDeviceModelID,
                                                ProcedureMultiAttribStateID,
                                                PageNumber,
                                                PageSize);
                while (oReader.Read())
                {
                    _Item = new Procedure();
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

        public List<Procedure> ProcedureAlarmGet(int DeviceID, int MultiAttribStateID)
        {
            Procedure _Item = default(Procedure);
            List<Procedure> Lista = new List<Procedure>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ProcedureAlarmGet(DeviceID, MultiAttribStateID);

                while (oReader.Read())
                {
                    _Item = new Procedure();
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

        public int ProcedureUpd(Procedure Item)
        {
            return ItemDAL.ProcedureUpd(Item);
        }

        public int ProcedureDel(int ProcedureID)
        {
            return ItemDAL.ProcedureDel(ProcedureID);
        }

        Procedure PopulateFromReader(SqlDataReader dr)
        {
            Procedure Item = new Procedure();
            Item.ProcedureID = Util.NullNumberToZero(dr["ProcedureID"]);
            Item.ProcedureSiteID = Util.NullNumberToZero(dr["ProcedureSiteID"]);
            Item.ProcedureName = Util.NullStringToEmpty(dr["ProcedureName"]);
            Item.ProcedureDescr = Util.NullStringToEmpty(dr["ProcedureDescr"]);
            Item.ObjectName = Util.NullStringToEmpty(dr["ObjectName"]);
            Item.ProcedureDeviceID = Util.NullNumberToZero(dr["ProcedureDeviceID"]);
            Item.ProcedureDeviceTypeID = Util.NullNumberToZero(dr["ProcedureDeviceTypeID"]);
            Item.ProcedureDeviceModelID = Util.NullNumberToZero(dr["ProcedureDeviceModelID"]);
            Item.ProcedureAttribID = Util.NullNumberToZero(dr["ProcedureAttribID"]);
            Item.ProcedureMultiAttribStateID = Util.NullNumberToZero(dr["ProcedureMultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.ProcedureActive = Util.NullBooleanToFalse(dr["ProcedureActive"]);
            Item.ProcedureMandatory = Util.NullBooleanToFalse(dr["ProcedureMandatory"]);

            if(Util.ColumnExists(dr, "TotalCount"))
                Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);

            if (Util.ColumnExists(dr, "TotalPages"))
                Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
