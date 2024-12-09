using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class TicketUpdate
    {
        #region attributes
        int         _TicketUpdateID;
        int         _TicketUpdateTicketID;
        int         _TicketUpdateUserID;
        String      _TicketUpdateUserName;
        int         _TicketUpdateAssignedUserID;
        String      _AssignedUserName;
        String      _TicketUpdateComment;
        int         _TicketUpdateStatusID;
        DateTime    _TicketUpdateDate;
        int         _TotalPages;
        int         _TotalCount;
        #endregion

        #region properties
        public int TicketUpdateID
        {
            get { return _TicketUpdateID; }
            set { _TicketUpdateID = value; }
        }
        public int TicketUpdateTicketID
        {
            get { return _TicketUpdateTicketID; }
            set { _TicketUpdateTicketID = value; }
        }
        public int TicketUpdateUserID
        {
            get { return _TicketUpdateUserID; }
            set { _TicketUpdateUserID = value; }
        }
        public String TicketUpdateUserName
        {
            get { return _TicketUpdateUserName; }
            set { _TicketUpdateUserName = value; }
        }
        public int TicketUpdateAssignedUserID
        {
            get { return _TicketUpdateAssignedUserID; }
            set { _TicketUpdateAssignedUserID = value; }
        }
        public String AssignedUserName
        {
            get { return _AssignedUserName; }
            set { _AssignedUserName = value; }
        }
        public String TicketUpdateComment
        {
            get { return _TicketUpdateComment; }
            set { _TicketUpdateComment = value; }
        }
        public int TicketUpdateStatusID
        {
            get { return _TicketUpdateStatusID; }
            set { _TicketUpdateStatusID = value; }
        }
        public DateTime TicketUpdateDate
        {
            get { return _TicketUpdateDate; }
            set { _TicketUpdateDate = value; }
        }
        public int TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }
        public int TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        #endregion
    }
}
