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
        private int _AcsUserCount;
        #endregion

        #region properties
        public int AcsUserCount
        {
            get { return _AcsUserCount; }
            set { _AcsUserCount = value; }
        }
        #endregion
    }
}
