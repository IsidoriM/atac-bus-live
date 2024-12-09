using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyActionLevelParam
    {
        #region attributes
        String  _NotifyActionsID;
        int     _NotifyLevelID;
        #endregion

        #region properties
        public String NotifyActionsID
        {
            get { return _NotifyActionsID; }
            set { _NotifyActionsID = value; }
        }
        public int NotifyLevelID
        {
            get { return _NotifyLevelID; }
            set { _NotifyLevelID = value; }
        }
        #endregion
    }
}
