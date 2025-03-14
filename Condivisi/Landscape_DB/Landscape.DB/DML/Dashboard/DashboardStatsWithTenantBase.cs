using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard
{
    public class DashboardStatsWithTenantBase : DashboardStatsBase
    {
        #region attributes
        private int _TenantID;
        private string _TenantName;
        #endregion

        #region properties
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
        #endregion
    }
}
