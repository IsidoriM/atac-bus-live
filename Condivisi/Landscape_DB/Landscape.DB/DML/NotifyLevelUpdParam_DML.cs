using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyLevelUpdParam
    {
        #region attributes
        int                             _NotifyLevelID;
        String                          _NotifyLevelName;
        String                          _NotifyLevelDescr;
        int                             _TenantID;
        string                          _TenantName;
        List<NotifyLevelGroupAddParam>  _Groups;
        List<int>                       _LocationsLevel;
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
        public List<NotifyLevelGroupAddParam> Groups
        {
            get { return _Groups; }
            set { _Groups = value; }
        }
        public List<int> LocationsLevel
        {
            get { return _LocationsLevel; }
            set { _LocationsLevel = value; }
        }
        #endregion
    }
}
