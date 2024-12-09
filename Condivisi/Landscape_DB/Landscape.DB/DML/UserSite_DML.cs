using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class UserSite
    {
        #region attributes
        int?    _UserSiteID;
        int     _UserSiteUserID;
        int     _UserSiteSiteID;
        #endregion

        #region properties
        public int? UserSiteID
        {
            get { return _UserSiteID; }
            set { _UserSiteID = value; }
        }
        public int UserSiteUserID
        {
            get { return _UserSiteUserID; }
            set { _UserSiteUserID = value; }
        }
        public int UserSiteSiteID
        {
            get { return _UserSiteSiteID; }
            set { _UserSiteSiteID = value; }
        }
        #endregion
    }
}
