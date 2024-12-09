using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class UserLogGetParam
    {
        #region attributes
        int         _Mode;
        int         _SiteID;
        int         _LocationID;
        int         _AttribID;
        int         _TicketID;
        int         _LogUserID;
        int         _DeviceID;
        DateTime    _DateFrom;
        DateTime    _DateTo;
        int         _PageNumber;
        int         _PageSize;
        #endregion

        #region properties
        public int Mode
        {
            get { return _Mode; }
            set { _Mode = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public int TicketID
        {
            get { return _TicketID; }
            set { _TicketID = value; }
        }
        public int LogUserID
        {
            get { return _LogUserID; }
            set { _LogUserID = value; }
        }
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public DateTime DateFrom
        {
            get { return _DateFrom; }
            set { _DateFrom = value; }
        }
        public DateTime DateTo
        {
            get { return _DateTo; }
            set { _DateTo = value; }
        }
        public int PageNumber
        {
            get { return _PageNumber; }
            set { _PageNumber = value; }
        }
        public int PageSize
        {
            get { return _PageSize; }
            set { _PageSize = value; }
        }
        #endregion
    }
}
