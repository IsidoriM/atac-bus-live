using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class TicketPriority_BLL : BLLBase
    {
        private TicketPriority_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public TicketPriority_BLL()
        {
            ItemDAL = new TicketPriority_DAL();
        }

        public List<TicketPriority> TicketPriorityGet()
        {
            TicketPriority _Item = default(TicketPriority);
            List<TicketPriority> Lista = new List<TicketPriority>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TicketPriorityGet();
                while (oReader.Read())
                {
                    _Item = new TicketPriority();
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

        TicketPriority PopulateFromReader(SqlDataReader dr)
        {
            TicketPriority Item = new TicketPriority();
            Item.TicketPriorityID = Util.NullNumberToZero(dr["TicketPriorityID"]);
            Item.TicketPriorityName = Util.NullStringToEmpty(dr["TicketPriorityName"]);
            Item.TicketPriorityDescr = Util.NullStringToEmpty(dr["TicketPriorityDescr"]);
            Item.TicketPriorityColor = Util.NullStringToEmpty(dr["TicketPriorityColor"]);
            Item.TicketPriorityBgColor = Util.NullStringToEmpty(dr["TicketPriorityBgColor"]);
            return Item;
        }
    }
}
