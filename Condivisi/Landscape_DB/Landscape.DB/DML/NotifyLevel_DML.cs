using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyLevel
    {
        #region attributes
        int     _NotifyLevelID;
        String  _NotifyLevelName;
        String  _NotifyLevelDescr;
        int     _TenantID;
        string  _TenantName;
        string  _LevelLocations;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int NotifyLevelID
        {
            get { return _NotifyLevelID; }
            set { _NotifyLevelID = value; }
        }
        public String NotifyLevelName
        {
            get { return _NotifyLevelName; }
            set { _NotifyLevelName = value; }
        }
        public String NotifyLevelDescr
        {
            get { return _NotifyLevelDescr; }
            set { _NotifyLevelDescr = value; }
        }
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        public string TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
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
        public string LevelLocations
        {
            get { return _LevelLocations; }
            set { _LevelLocations = value; }
        }
        #endregion
    }
}
