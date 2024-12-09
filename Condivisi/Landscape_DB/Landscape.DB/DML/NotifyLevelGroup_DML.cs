using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyLevelGroup
    {
        #region attributes
        int     _NotifyLevelID;
        string  _NotifyLevelName;
        string  _NotifyLevelDescr;
        int     _NotifyGroupID;
        string  _NotifyGroupName;
        int     _TenantID;
        string  _TenantName;
        string  _Actions;
        #endregion

        #region properties
        public int NotifyLevelID
        {
            get { return _NotifyLevelID; }
            set { _NotifyLevelID = value; }
        }
        public string NotifyLevelName
        {
            get { return _NotifyLevelName; }
            set { _NotifyLevelName = value; }
        }
        public string NotifyLevelDescr
        {
            get { return _NotifyLevelDescr; }
            set { _NotifyLevelDescr = value; }
        }
        public int NotifyGroupID
        {
            get { return _NotifyGroupID; }
            set { _NotifyGroupID = value; }
        }
        public string NotifyGroupName
        {
            get { return _NotifyGroupName; }
            set { _NotifyGroupName = value; }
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
        public string Actions
        {
            get { return _Actions; }
            set { _Actions = value; }
        }
        #endregion
    }
}
