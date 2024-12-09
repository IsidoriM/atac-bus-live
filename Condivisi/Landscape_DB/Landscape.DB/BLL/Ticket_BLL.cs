using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Ticket_BLL : BLLBase
    {
        private Ticket_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Ticket_BLL()
        {
            ItemDAL = new Ticket_DAL();
        }

        public List<Ticket> TicketGet(  int UserID,
                                        int TicketID,
                                        int SiteID,
                                        int TicketDeviceID,
                                        int TicketAttribID,
                                        int TicketMultiAttribStateID,
                                        int TicketOwnerUserID,
                                        int TicketAssignedUserID,
                                        int TicketTicketMinStatusID,
                                        int TicketTicketMaxStatusID,
                                        int PageNumber,
                                        int PageSize,
                                        String TicketDescr)
        {
            Ticket _Item = default(Ticket);
            List<Ticket> Lista = new List<Ticket>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TicketGet(UserID,
                                            TicketID,
                                            SiteID,
                                            TicketDeviceID,
                                            TicketAttribID,
                                            TicketMultiAttribStateID,
                                            TicketOwnerUserID,
                                            TicketAssignedUserID,
                                            TicketTicketMinStatusID,
                                            TicketTicketMaxStatusID,
                                            PageNumber,
                                            PageSize,
                                            TicketDescr);
                while (oReader.Read())
                {
                    _Item = new Ticket();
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

        public int TicketUpd(int UserID, Ticket Item, ref bool StatusChanged)
        {
            return ItemDAL.TicketUpd(UserID, Item, ref StatusChanged);
        }

        public int TicketDel(int UserID, int TicketID)
        {
            return ItemDAL.TicketDel(UserID, TicketID);
        }

        Ticket PopulateFromReader(SqlDataReader dr)
        {
            Ticket Item = new Ticket();
            Item.TicketID = Util.NullNumberToZero(dr["TicketID"]);
            Item.TicketDescr = Util.NullStringToEmpty(dr["TicketDescr"]);
            Item.TicketDeviceID = Util.NullNumberToZero(dr["TicketDeviceID"]);
            Item.TicketAttribID = Util.NullNumberToZero(dr["TicketAttribID"]);
            Item.TicketMultiAttribStateID = Util.NullNumberToZero(dr["TicketMultiAttribStateID"]);
            Item.TicketOwnerUserID = Util.NullNumberToZero(dr["TicketOwnerUserID"]);
            Item.TicketAssignedUserID = Util.NullNumberToZero(dr["TicketAssignedUserID"]);
            Item.TicketTicketStatusID = Util.NullNumberToZero(dr["TicketTicketStatusID"]);
            Item.TicketTicketPriorityID = Util.NullNumberToZero(dr["TicketTicketPriorityID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceModelID = Util.NullNumberToZero(dr["DeviceModelID"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.DeviceStatus = Util.NullStringToEmpty(dr["DeviceStatus"]);
            Item.DeviceSerialNumb = Util.NullStringToEmpty(dr["DeviceSerialNumb"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.TicketStatusName = Util.NullStringToEmpty(dr["TicketStatusName"]);
            Item.TicketPriorityName = Util.NullStringToEmpty(dr["TicketPriorityName"]);
            Item.OwnerUserName = Util.NullStringToEmpty(dr["OwnerUserName"]);
            Item.OwnerGivenName = Util.NullStringToEmpty(dr["OwnerGivenName"]);
            Item.OwnerUserSurname = Util.NullStringToEmpty(dr["OwnerUserSurname"]);
            Item.OwnerUserEmail = Util.NullStringToEmpty(dr["OwnerUserEmail"]);
            Item.OwnerUserPhone = Util.NullStringToEmpty(dr["OwnerUserPhone"]);
            Item.OwnerUserCompany = Util.NullStringToEmpty(dr["OwnerUserCompany"]);

            Item.AssignedUserName = Util.NullStringToEmpty(dr["AssignedUserName"]);
            Item.AssignedGivenName = Util.NullStringToEmpty(dr["AssignedGivenName"]);
            Item.AssignedUserSurname = Util.NullStringToEmpty(dr["AssignedUserSurname"]);
            Item.AssignedUserEmail = Util.NullStringToEmpty(dr["AssignedUserEmail"]);
            Item.AssignedUserPhone = Util.NullStringToEmpty(dr["AssignedUserPhone"]);
            Item.AssignedUserCompany = Util.NullStringToEmpty(dr["AssignedUserCompany"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.TicketAddDate = Util.NullDateTimeToMin(dr["TicketAddDate"]);
            Item.TicketUpdDate = Util.NullDateTimeToMin(dr["TicketUpdDate"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            
            return Item;
        }
    }
}
