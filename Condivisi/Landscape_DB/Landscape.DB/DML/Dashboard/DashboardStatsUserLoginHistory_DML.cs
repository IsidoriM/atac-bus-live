using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard
{
    public class DashboardStatsUserLoginHistory : DashboardStatsBase
    {
        #region Attributes
        private DateTime _AuditTrailDate;
        private string _AuditTrailIPAddress;
        private int _Status;
        #endregion

        #region Properties
        public DateTime AuditTrailDate
        {
            get { return _AuditTrailDate; }
            set { _AuditTrailDate = value; }
        }

        public string AuditTrailIPAddress
        {
            get { return _AuditTrailIPAddress; }
            set { _AuditTrailIPAddress = value; }
        }

        public int Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        #endregion
    }
}
