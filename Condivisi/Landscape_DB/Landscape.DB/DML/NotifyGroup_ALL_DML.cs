using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class NotifyGroup_ALL
    {
        #region attributes
        int _NotifyGroupID;
        string _NotifyGroupName;
        string _NotifyGroupDescr;
        List<int> _NotifyUserIDs;
        Dictionary<int, List<int>> _NotifyUserIDs_NotifyTime;
        int _TotalPages;
        int _TotalCount;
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
        public List<int> NotifyUserIDs {
                get { return _NotifyUserIDs; }
                set { _NotifyUserIDs = value; }
            }

        public Dictionary<int, List<int>> NotifyUserGroups_NotifyTime
        {
            get { return _NotifyUserIDs_NotifyTime; }
            set { _NotifyUserIDs_NotifyTime = value; }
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

