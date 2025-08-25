using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsBadgeFilter
{
    public class AcsUserBadgeFilter
    {
        public int? AcsUserID { get; set; }
        public int? AcsBadgeID { get; set; }

        public string AcsUserName { get; set; }
        public string AcsUserLastName { get; set; }
        public string AcsCompanyName { get; set; }
        public string AcsUserFiscalCode { get; set; }
        public string AcsUserBadgeDateStart { get; set; }
        public string AcsUserBadgeDateEnd { get; set; }

        public string AcsBadgeCode { get; set; }
        public string AcsBadgeSN { get; set; }

        public bool? AcsUserBadgeActive { get; set; }

        public List<int> TenantIDs { get; set; }

        public string OrderByField { get; set; } = "AcsUserBadgeID";
        public string OrderByDir { get; set; } = "ASC";

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }

        public AcsUserBadgeFilter()
        {
            TenantIDs = new List<int>();
        }
    }
}
