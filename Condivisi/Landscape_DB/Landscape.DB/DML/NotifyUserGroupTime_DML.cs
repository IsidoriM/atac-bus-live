using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class NotifyUserGroupTime
    {

            #region attributes
            int _NotifyUserGroupID;
            int _NotifyUserGroupTimeID;
            int _NotifyTimeID;
            int _TotalPages;
            int _TotalCount;
            #endregion

            #region properties
            public int NotifyUserGroupID
            {
                get { return _NotifyUserGroupID; }
                set { _NotifyUserGroupID = value; }
            }
            public int NotifyUserGroupTimeID
        {
                get { return _NotifyUserGroupTimeID; }
                set { _NotifyUserGroupTimeID = value; }
            }
            public int NotifyTimeID
        {
                get { return _NotifyTimeID; }
                set { _NotifyTimeID = value; }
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
