using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyAction
    {
        #region attributes
        int     _NotifyActionID;
        String  _NotifyActionName;
        String  _NotifyActionDescr;
        int     _NotifyActionNotifyGroupID;
        #endregion

        #region properties
        public int NotifyActionID
        {
            get { return _NotifyActionID; }
            set { _NotifyActionID = value; }
        }
        public String NotifyActionName
        {
            get { return _NotifyActionName; }
            set { _NotifyActionName = value; }
        }
        public String NotifyActionDescr
        {
            get { return _NotifyActionDescr; }
            set { _NotifyActionDescr = value; }
        }
        public int NotifyActionNotifyGroupID
        {
            get { return _NotifyActionNotifyGroupID; }
            set { _NotifyActionNotifyGroupID = value; }
        }
        #endregion
    }
}
