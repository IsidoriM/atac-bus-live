using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsBadgeFilter
{
    public class AcsBadgeFilter
    {
        public int? AcsBadgeID { get; set; }
        public string AcsBadgeCode { get; set; }
        public string AcsBadgeSN { get; set; }
        public bool? AcsUserBadgeActive { get; set; }
        public bool? AcsBadgeAssigned { get; set; }

        public string AcsUserBadgeDateStart { get; set; }
        public string AcsUserBadgeDateEnd { get; set; }

        public int? AcsUserBadgeRevalHours { get; set; }
        public int? AcsUserBadgeRevalStartHours { get; set; }
        public int? AcsUserBadgeRevalEndHours { get; set; }

        public List<int> TenantIDs { get; set; }

        public string OrderByField { get; set; } = "AcsBadgeCode";
        public string OrderByDir { get; set; } = "ASC";

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }

        public AcsBadgeFilter()
        {
            TenantIDs = new List<int>();
        }
    }
}
