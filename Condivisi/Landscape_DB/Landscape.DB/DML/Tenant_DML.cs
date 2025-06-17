using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Tenant
    {
        #region attributes
        int?     _TenantID;
        string  _TenantName;
        string  _TenantDescr;
        string _TenantCodTerr;
        int[]   _SiteRegions;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int? TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        public string TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
        }
        public string TenantDescr
        {
            get { return _TenantDescr; }
            set { _TenantDescr = value; }
        }
        public string TenantCodTerr
        {
            get { return _TenantCodTerr; }
            set { _TenantCodTerr = value; }
        }
       
        public int[] SiteRegions
        {
            get { return _SiteRegions; }
            set { _SiteRegions = value; }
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
