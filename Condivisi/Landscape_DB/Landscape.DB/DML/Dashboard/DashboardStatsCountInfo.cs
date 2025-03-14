using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard
{
    public class DashboardStatsCountInfo : DashboardStatsBase
    {
        #region attributes
        private int _AcsUserCount;
        private int _DeviceCount;
        private int _AccessCount;
        private int _SiteCount;
        private int _TenantCount;
        #endregion

        #region properties
        public int TenantCount
        {
            get { return _TenantCount; }
            set { _TenantCount = value; }
        }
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

        public int AccessCount
        {
            get { return _AccessCount; }
            set { _AccessCount = value; }
        }

        public int SiteCount
        {
            get { return _SiteCount; }
            set { _SiteCount = value; }
        }
        #endregion
    }
}
