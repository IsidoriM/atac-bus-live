using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class Region
    {
        #region attributes
        int     _RegionID;
        string  _RegionName;
        string  _RegionDescr;
        int     _TenantID;
        string  _TenantName;
        string  _TenantCodTerr;
        #endregion

        #region properties
        public int RegionID
        {
            get { return _RegionID; }
            set { _RegionID = value; }
        }
        public string RegionName
        {
            get { return _RegionName; }
            set { _RegionName = value; }
        }
        public string RegionDescr
        {
            get { return _RegionDescr; }
            set { _RegionDescr = value; }
        }
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        public string TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
        }
        public string TenantCodTerr
        {
            get { return _TenantCodTerr; }
            set { _TenantCodTerr = value; }
        }
        #endregion
    }
}
