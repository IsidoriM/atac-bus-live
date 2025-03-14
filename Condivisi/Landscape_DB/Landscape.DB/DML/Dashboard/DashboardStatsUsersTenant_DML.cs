using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard
{
    public class DashboardStatsUsersTenant : DashboardStatsWithTenantBase
    {
        #region attributes
        private int _UserCount;
        #endregion

        #region properties
        public int UserCount
        {
            get { return _UserCount; }
            set { _UserCount = value; }
        }
        #endregion
    }
}
