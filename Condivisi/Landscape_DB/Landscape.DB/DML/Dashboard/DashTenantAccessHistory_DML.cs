using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard
{
    public class DashTenantAccessHistory : DashboardStatsWithTenantBase
    {
        #region Attributes
        private DateTime _AcsAccessDate;
        private string _AcsUserName;
        private string _AcsUserLastName;
        private string _AcsEventName;
        private string _AcsEventAuthorized;
        private int _AccessCount;
        private int _AcsAccessID;
        private int _TotalAccessCount;
        #endregion

        #region Properties
        public DateTime AcsAccessDate
        {
            get { return _AcsAccessDate; }
            set { _AcsAccessDate = value; }
        }

        public string AcsUserName
        {
            get { return _AcsUserName; }
            set { _AcsUserName = value; }
        }

        public string AcsUserLastName
        {
            get { return _AcsUserLastName; }
            set { _AcsUserLastName = value; }
        }


        public string AcsEventName
        {
            get { return _AcsEventName; }
            set { _AcsEventName = value; }
        }

        public string AcsEventAuthorized
        {
            get { return _AcsEventAuthorized; }
            set { _AcsEventAuthorized = value; }
        }

        public int AccessCount
        {
            get { return _AccessCount; }
            set { _AccessCount = value; }
        }

        public int AcsAccessID
        {
            get { return _AcsAccessID; }
            set { _AcsAccessID = value; }
        }

        public int TotalAccessCount
        {
            get { return _TotalAccessCount; }
            set { _TotalAccessCount = value; }
        }
        #endregion
    }
}
