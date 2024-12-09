using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class LocationTenant
    {
        #region attributes
        int     _LocationTenantID;
        int     _LocationID;
        int     _TenantID;
        #endregion

        #region properties

        public int LocationTenantID
        {
            get { return _LocationTenantID; }
            set { _LocationTenantID = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        #endregion
    }
}
