using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class TicketStatus_BLL : BLLBase
    {
        private TicketStatus_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public TicketStatus_BLL()
        {
            ItemDAL = new TicketStatus_DAL();
        }

        public List<TicketStatus> TicketStatusGet()
        {
            TicketStatus _Item = default(TicketStatus);
            List<TicketStatus> Lista = new List<TicketStatus>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TicketStatusGet();
                while (oReader.Read())
                {
                    _Item = new TicketStatus();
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

        TicketStatus PopulateFromReader(SqlDataReader dr)
        {
            TicketStatus Item = new TicketStatus();
            Item.TicketStatusID = Util.NullNumberToZero(dr["TicketStatusID"]);
            Item.TicketStatusName = Util.NullStringToEmpty(dr["TicketStatusName"]);
            Item.TicketStatusDescr = Util.NullStringToEmpty(dr["TicketStatusDescr"]);
            Item.TicketStatusOwnerUserAdd = Util.NullBooleanToFalse(dr["TicketStatusOwnerUserAdd"]);
            Item.TicketStatusOwnerUserUpd = Util.NullBooleanToFalse(dr["TicketStatusOwnerUserUpd"]);
            Item.TicketStatusAssignedUserUpd = Util.NullBooleanToFalse(dr["TicketStatusAssignedUserUpd"]);
            return Item;
        }
    }
}
