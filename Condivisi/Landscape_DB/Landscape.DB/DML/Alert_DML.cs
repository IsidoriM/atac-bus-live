using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Alert
    {
        #region attributes
        int     _AlertID;
        String  _AlertName;
        String  _AlertDescr;
        String  _AlertMessage;
        int     _AlertDeviceID;
        int     _AlertDeviceTypeID;
        int     _AlertDeviceModelID;
        int     _AlertAttribID;
        int     _AlertMultiAttribStateID;
        int     _AlertCloseMultiAttribStateID;
        String  _MultiAttribStateName;
        int     _AlertSiteID;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int AlertID
        {
            get { return _AlertID; }
            set { _AlertID = value; }
        }
        public String AlertName
        {
            get { return _AlertName; }
            set { _AlertName = value; }
        }
        public String AlertDescr
        {
            get { return _AlertDescr; }
            set { _AlertDescr = value; }
        }
        public String AlertMessage
        {
            get { return _AlertMessage; }
            set { _AlertMessage = value; }
        }
        public int AlertDeviceID
        {
            get { return _AlertDeviceID; }
            set { _AlertDeviceID = value; }
        }
        public int AlertDeviceTypeID
        {
            get { return _AlertDeviceTypeID; }
            set { _AlertDeviceTypeID = value; }
        }
        public int AlertDeviceModelID
        {
            get { return _AlertDeviceModelID; }
            set { _AlertDeviceModelID = value; }
        }
        public int AlertAttribID
        {
            get { return _AlertAttribID; }
            set { _AlertAttribID = value; }
        }
        public int AlertMultiAttribStateID
        {
            get { return _AlertMultiAttribStateID; }
            set { _AlertMultiAttribStateID = value; }
        }
        public int AlertCloseMultiAttribStateID
        {
            get { return _AlertCloseMultiAttribStateID; }
            set { _AlertCloseMultiAttribStateID = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public int AlertSiteID
        {
            get { return _AlertSiteID; }
            set { _AlertSiteID = value; }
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
