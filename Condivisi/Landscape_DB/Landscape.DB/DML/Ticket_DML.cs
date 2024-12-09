using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Ticket
    {
        #region attributes
        int         _TicketID;
        String      _TicketDescr;
	    int         _TicketDeviceID;
	    int         _TicketAttribID;
	    int         _TicketMultiAttribStateID;
	    int         _TicketOwnerUserID;
	    int         _TicketAssignedUserID;
	    int         _TicketTicketStatusID;
	    int         _TicketTicketPriorityID;
        String      _DeviceName;
        int         _DeviceTypeID;
        String      _DeviceTypeName;
        int         _DeviceModelID;
        String      _DeviceModelName;
        String      _DeviceStatus;
        String      _DeviceSerialNumb;
        String      _LocationName;
        String      _TicketStatusName;
        String      _OwnerUserName;
        String      _OwnerGivenName;
        String      _OwnerUserSurname;
        String      _OwnerUserEmail;
        String      _OwnerUserPhone;
        String      _OwnerUserCompany;
        String      _AssignedUserName;
        String      _AssignedGivenName;
        String      _AssignedUserSurname;
        String      _AssignedUserEmail;
        String      _AssignedUserPhone;
        String      _AssignedUserCompany;
        String      _AttribName;
        String      _MultiAttribStateName;
        String      _TicketPriorityName;
        String      _TicketUpdateComment;
	    DateTime    _TicketAddDate;
	    DateTime    _TicketUpdDate;
        int         _SiteID;
        String      _SiteName;
        int         _TotalPages;
        int         _TotalCount;
        #endregion

        #region properties
        public int TicketID
        {
            get { return _TicketID; }
            set { _TicketID = value; }
        }
        public String TicketDescr
        {
            get { return _TicketDescr; }
            set { _TicketDescr = value; }
        }
        public int TicketDeviceID
        {
            get { return _TicketDeviceID; }
            set { _TicketDeviceID = value; }
        }
        public int TicketAttribID
        {
            get { return _TicketAttribID; }
            set { _TicketAttribID = value; }
        }
        public int TicketMultiAttribStateID
        {
            get { return _TicketMultiAttribStateID; }
            set { _TicketMultiAttribStateID = value; }
        }
        public int TicketOwnerUserID
        {
            get { return _TicketOwnerUserID; }
            set { _TicketOwnerUserID = value; }
        }
        public int TicketAssignedUserID
        {
            get { return _TicketAssignedUserID; }
            set { _TicketAssignedUserID = value; }
        }
        public int TicketTicketStatusID
        {
            get { return _TicketTicketStatusID; }
            set { _TicketTicketStatusID = value; }
        }
        public int TicketTicketPriorityID
        {
            get { return _TicketTicketPriorityID; }
            set { _TicketTicketPriorityID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public int DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public String DeviceStatus
        {
            get { return _DeviceStatus; }
            set { _DeviceStatus = value; }
        }
        public String DeviceSerialNumb
        {
            get { return _DeviceSerialNumb; }
            set { _DeviceSerialNumb = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public String TicketStatusName
        {
            get { return _TicketStatusName; }
            set { _TicketStatusName = value; }
        }
        public String OwnerUserName
        {
            get { return _OwnerUserName; }
            set { _OwnerUserName = value; }
        }
        public String OwnerGivenName
        {
            get { return _OwnerGivenName; }
            set { _OwnerGivenName = value; }
        }
        public String OwnerUserSurname
        {
            get { return _OwnerUserSurname; }
            set { _OwnerUserSurname = value; }
        }
        public String OwnerUserEmail
        {
            get { return _OwnerUserEmail; }
            set { _OwnerUserEmail = value; }
        }
        public String OwnerUserPhone
        {
            get { return _OwnerUserPhone; }
            set { _OwnerUserPhone = value; }
        }
        public String OwnerUserCompany
        {
            get { return _OwnerUserCompany; }
            set { _OwnerUserCompany = value; }
        }
        public String AssignedUserName
        {
            get { return _AssignedUserName; }
            set { _AssignedUserName = value; }
        }
        public String AssignedGivenName
        {
            get { return _AssignedGivenName; }
            set { _AssignedGivenName = value; }
        }
        public String AssignedUserSurname
        {
            get { return _AssignedUserSurname; }
            set { _AssignedUserSurname = value; }
        }
        public String AssignedUserEmail
        {
            get { return _AssignedUserEmail; }
            set { _AssignedUserEmail = value; }
        }
        public String AssignedUserPhone
        {
            get { return _AssignedUserPhone; }
            set { _AssignedUserPhone = value; }
        }
        public String AssignedUserCompany
        {
            get { return _AssignedUserCompany; }
            set { _AssignedUserCompany = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public String TicketPriorityName
        {
            get { return _TicketPriorityName; }
            set { _TicketPriorityName = value; }
        }
        public String TicketUpdateComment
        {
            get { return _TicketUpdateComment; }
            set { _TicketUpdateComment = value; }
        }
        public DateTime TicketAddDate
        {
            get { return _TicketAddDate; }
            set { _TicketAddDate = value; }
        }
        public DateTime TicketUpdDate
        {
            get { return _TicketUpdDate; }
            set { _TicketUpdDate = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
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
