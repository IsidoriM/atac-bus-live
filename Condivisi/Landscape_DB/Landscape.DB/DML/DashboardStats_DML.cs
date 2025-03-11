using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class DashboardStats
    {
        #region attributes
        int _TenantID;
        String _TenantName;
        int _UserCount;
        #endregion

        #region properties
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        public String TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
        }
        public int UserCount
        {
            get { return _UserCount; }
            set { _UserCount = value; }
        }
        #endregion

    }
}
