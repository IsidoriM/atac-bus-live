using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class SiteTenant
    {
        #region attributes
        int _SiteTenantID;
        int _SiteID;
        int _TenantID;
        #endregion

        #region properties

        public int SiteTenantID
        {
            get { return _SiteTenantID; }
            set { _SiteTenantID = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        #endregion
    }
}
