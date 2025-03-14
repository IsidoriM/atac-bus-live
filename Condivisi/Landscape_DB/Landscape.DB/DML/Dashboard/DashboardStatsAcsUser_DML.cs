using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard
{
    public class DashboardStatsAcsUser : DashboardStatsWithTenantBase
    {
        #region attributes
        private int _AcsUserCount;
        private bool _IsCurrentUser;
        #endregion

        #region properties
        public int AcsUserCount
        {
            get { return _AcsUserCount; }
            set { _AcsUserCount = value; }
        }

        public bool IsCurrentUser
        {
            get { return _IsCurrentUser; }
            set { _IsCurrentUser = value; }
        }
        #endregion
    }
}
