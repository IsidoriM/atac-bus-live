using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusHistoryStatListParam
    {
        #region attributes
        DateTime _DateFrom;
        DateTime _DateTo;
        String _DeviceID;
        String _DeviceTypeID;
        String _DeviceModelID;
        String _LocationID;
        String _SiteID;
        String _AttribID;
        String _MultiAttribStateID;
        #endregion

        #region properties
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
        public String DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public String DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public String DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public String LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public String SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public String AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public String MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        #endregion
    }
}
