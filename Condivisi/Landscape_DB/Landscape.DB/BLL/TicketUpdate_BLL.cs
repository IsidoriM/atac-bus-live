using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class TicketUpdate_BLL : BLLBase
    {
        private TicketUpdate_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public TicketUpdate_BLL()
        {
            ItemDAL = new TicketUpdate_DAL();
        }

        public List<TicketUpdate> TicketUpdateGet(  int UserID,
                                                    int TicketUpdateID,
                                                    int TicketUpdateTicketID,
                                                    String TicketUpdateComment,
                                                    int TicketUpdateStatusID,
                                                    int PageNumber,
                                                    int PageSize)
        {
            TicketUpdate _Item = default(TicketUpdate);
            List<TicketUpdate> Lista = new List<TicketUpdate>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TicketUpdateGet(  UserID,
                                                    TicketUpdateID,
                                                    TicketUpdateTicketID,
                                                    TicketUpdateComment,
                                                    TicketUpdateStatusID,
                                                    PageNumber,
                                                    PageSize);
                while (oReader.Read())
                {
                    _Item = new TicketUpdate();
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

        public int TicketUpdateUpd(TicketUpdate Item)
        {
            return ItemDAL.TicketUpdateUpd(Item);
        }

        public int TicketUpdateDel(int UserID, int TicketUpdateID)
        {
            return ItemDAL.TicketUpdateDel(UserID, TicketUpdateID);
        }

        TicketUpdate PopulateFromReader(SqlDataReader dr)
        {
            TicketUpdate Item = new TicketUpdate();
            Item.TicketUpdateID = Util.NullNumberToZero(dr["TicketUpdateID"]);
            Item.TicketUpdateTicketID = Util.NullNumberToZero(dr["TicketUpdateTicketID"]);
            Item.TicketUpdateUserID = Util.NullNumberToZero(dr["TicketUpdateUserID"]);
            Item.TicketUpdateUserName = Util.NullStringToEmpty(dr["UpdateUserName"]);
            Item.TicketUpdateAssignedUserID = Util.NullNumberToZero(dr["TicketUpdateAssignedUserID"]);
            Item.AssignedUserName = Util.NullStringToEmpty(dr["AssignedUserName"]);
            Item.TicketUpdateComment = Util.NullStringToEmpty(dr["TicketUpdateComment"]);
            Item.TicketUpdateStatusID = Util.NullNumberToZero(dr["TicketUpdateStatusID"]);
            Item.TicketUpdateDate = Util.NullDateTimeToMin(dr["TicketUpdateDate"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
