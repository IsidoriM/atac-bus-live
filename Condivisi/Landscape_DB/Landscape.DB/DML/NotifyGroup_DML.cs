using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyGroup
    {
        #region attributes
        int     _NotifyGroupID;
        string  _NotifyGroupName;
        string  _NotifyGroupDescr;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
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
        public string NotifyGroupDescr
        {
            get { return _NotifyGroupDescr; }
            set { _NotifyGroupDescr = value; }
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
