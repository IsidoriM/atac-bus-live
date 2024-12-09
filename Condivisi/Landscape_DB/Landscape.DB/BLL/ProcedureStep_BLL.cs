using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class ProcedureStep_BLL : BLLBase
    {
        private ProcedureStep_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public ProcedureStep_BLL()
        {
            ItemDAL = new ProcedureStep_DAL();
        }

        public List<ProcedureStep> ProcedureStepGet(int ProcedureStepID, int ProcedureStepProcedureID, int PageNumber, int PageSize, String ProcedureStepDescr)
        {
            ProcedureStep _Item = default(ProcedureStep);
            List<ProcedureStep> Lista = new List<ProcedureStep>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ProcedureStepGet(ProcedureStepID, ProcedureStepProcedureID, PageNumber, PageSize, ProcedureStepDescr);
                while (oReader.Read())
                {
                    _Item = new ProcedureStep();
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

        public int ProcedureStepUpd(ProcedureStep Item)
        {
            return ItemDAL.ProcedureStepUpd(Item);
        }

        public int ProcedureStepSwp(int ProcedureStepID1, int ProcedureStepID2,
                                    int ProcedureStepOrder1, int ProcedureStepOrder2)
        {
            return ItemDAL.ProcedureStepSwp(ProcedureStepID1, ProcedureStepID2, ProcedureStepOrder1, ProcedureStepOrder2);
        }
        public int ProcedureStepDel(int ProcedureStepID)
        {
            return ItemDAL.ProcedureStepDel(ProcedureStepID);
        }

        ProcedureStep PopulateFromReader(SqlDataReader dr)
        {
            ProcedureStep Item = new ProcedureStep();
            Item.ProcedureStepID = Util.NullNumberToZero(dr["ProcedureStepID"]);
            Item.ProcedureStepDescr = Util.NullStringToEmpty(dr["ProcedureStepDescr"]);
            Item.ProcedureStepProcedureID = Util.NullNumberToZero(dr["ProcedureStepProcedureID"]);
            Item.ProcedureStepRoleID = Util.NullNumberToZero(dr["ProcedureStepRoleID"]);
            Item.ProcedureStepOrder = Util.NullNumberToZero(dr["ProcedureStepOrder"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
