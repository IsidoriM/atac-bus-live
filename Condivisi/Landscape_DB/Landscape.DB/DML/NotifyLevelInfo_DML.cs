using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyLevelInfo
    {
        #region attributes
        int     _NotifyLevelID;
        String  _NotifyLevelName;
        String  _Actions;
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
        public String Actions
        {
            get { return _Actions; }
            set { _Actions = value; }
        }
        #endregion
    }
}
