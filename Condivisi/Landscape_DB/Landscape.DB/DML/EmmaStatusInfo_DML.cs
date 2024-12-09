using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class EmmaStatusInfo
    {
        #region attributes
        DateTime    _StatusUpdate;
        String      _DeviceName;
        String      _DeviceTypeName;
        String      _DeviceModelName;
        String      _LocationName;
        String      _SiteName;
        String      _MultiAttribName;
        String      _MultiAttribStateName;
        int         _SiteID;
        int         _LocationID;
        #endregion

        #region properties
        public DateTime StatusUpdate
        {
            get { return _StatusUpdate; }
            set { _StatusUpdate = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public String MultiAttribName
        {
            get { return _MultiAttribName; }
            set { _MultiAttribName = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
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
        
        #endregion
    }
}
