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
        private int _DeviceCount;
        private int _SiteCount;
        #endregion

        #region properties
        public int AcsUserCount
        {
            get { return _AcsUserCount; }
            set { _AcsUserCount = value; }
        }

        public int DeviceCount
        {
            get { return _DeviceCount; }
            set { _DeviceCount = value; }
        }

        public int SiteCount
        {
            get { return _SiteCount; }
            set { _SiteCount = value; }
        }
        #endregion
    }
}
