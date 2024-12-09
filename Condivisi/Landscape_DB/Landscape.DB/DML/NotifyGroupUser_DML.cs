using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class NotifyUserGroup
    {
        
        #region attributes
        int     _NotifyUserGroupID;
        int     _NotifyGroupID;
        int     _NotifyUserID;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int NotifyUserGroupID
        {
            get { return _NotifyUserGroupID; }
            set { _NotifyUserGroupID = value; }
        }
        public int NotifyGroupID
        {
            get { return _NotifyGroupID; }
            set { _NotifyGroupID = value; }
        }
        public int NotifyUserID
        {
            get { return _NotifyUserID; }
            set { _NotifyUserID = value; }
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

