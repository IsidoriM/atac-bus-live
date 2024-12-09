using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusAlarmNotifyLevelParam
    {
        #region attributes
        int _SiteID;
        #endregion

        #region properties
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        #endregion
    }
}
