using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.BLL
{
    public class AuditTrail_BLL : BLLBase
    {
        private AuditTrail_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AuditTrail_BLL()
        {
            ItemDAL = new AuditTrail_DAL();
        }

        public void AuditTrailAdd(AuditTrail item)
        {
            try
            {
                ItemDAL.AuditTrailAdd(item);
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento dell'AuditTrail", ex);
            }
        }
    }
}
