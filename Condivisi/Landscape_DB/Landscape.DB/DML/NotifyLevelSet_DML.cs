using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyLevelSet
    {
        #region attributes
        int     _NotifyLevelSetID;
        int     _NotifyLevelSetDeviceID;
        int     _NotifyLevelSetMultiAttribID;
        int     _NotifyLevelSetMultiAttribStateID;
        int     _NotifyLevelSetLevelID;
        String  _NotifyLevelName;
        String  _MultiAttribName;
        String  _MultiAttribStateName;
        String  _DeviceName;
        int     _SiteID;
        String  _SiteName;
        int     _LocationID;
        String  _LocationName;
        int     _NotifyLevelSetDelay;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int NotifyLevelSetID
        {
            get { return _NotifyLevelSetID; }
            set { _NotifyLevelSetID = value; }
        }
        public int NotifyLevelSetDeviceID
        {
            get { return _NotifyLevelSetDeviceID; }
            set { _NotifyLevelSetDeviceID = value; }
        }
        public int NotifyLevelSetMultiAttribID
        {
            get { return _NotifyLevelSetMultiAttribID; }
            set { _NotifyLevelSetMultiAttribID = value; }
        }
        public int NotifyLevelSetMultiAttribStateID
        {
            get { return _NotifyLevelSetMultiAttribStateID; }
            set { _NotifyLevelSetMultiAttribStateID = value; }
        }
        public int NotifyLevelSetLevelID
        {
            get { return _NotifyLevelSetLevelID; }
            set { _NotifyLevelSetLevelID = value; }
        }
        public String NotifyLevelName
        {
            get { return _NotifyLevelName; }
            set { _NotifyLevelName = value; }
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
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public int NotifyLevelSetDelay
        {
            get { return _NotifyLevelSetDelay; }
            set { _NotifyLevelSetDelay = value; }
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
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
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
