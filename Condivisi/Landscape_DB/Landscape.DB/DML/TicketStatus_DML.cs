using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class TicketStatus
    {
        #region attributes
        int     _TicketStatusID;
        String  _TicketStatusName;
        String  _TicketStatusDescr;
        bool    _TicketStatusOwnerUserAdd;
        bool    _TicketStatusOwnerUserUpd;
        bool    _TicketStatusAssignedUserUpd;
        #endregion

        #region properties
        public int TicketStatusID
        {
            get { return _TicketStatusID; }
            set { _TicketStatusID = value; }
        }
        public String TicketStatusName
        {
            get { return _TicketStatusName; }
            set { _TicketStatusName = value; }
        }
        public String TicketStatusDescr
        {
            get { return _TicketStatusDescr; }
            set { _TicketStatusDescr = value; }
        }
        public bool TicketStatusOwnerUserAdd
        {
            get { return _TicketStatusOwnerUserAdd; }
            set { _TicketStatusOwnerUserAdd = value; }
        }
        public bool TicketStatusOwnerUserUpd
        {
            get { return _TicketStatusOwnerUserUpd; }
            set { _TicketStatusOwnerUserUpd = value; }
        }
        public bool TicketStatusAssignedUserUpd
        {
            get { return _TicketStatusAssignedUserUpd; }
            set { _TicketStatusAssignedUserUpd = value; }
        }
        #endregion
    }
}
