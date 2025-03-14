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
        private DateTime _LogOperatorDate;
        #endregion

        #region Properties
        public DateTime LogOperatorDate
        {
            get { return _LogOperatorDate; }
            set { _LogOperatorDate = value; }
        }
        #endregion
    }
}
