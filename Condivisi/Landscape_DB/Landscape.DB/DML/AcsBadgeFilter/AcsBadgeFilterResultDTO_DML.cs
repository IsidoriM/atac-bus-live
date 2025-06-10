using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsBadgeFilter
{
    public class AcsBadgeFilterResultDTO
    {
        public int AcsBadgeID { get; set; }
        public string AcsBadgeCode { get; set; }
        public string AcsBadgeSN { get; set; }
        public int AcsBadgeTenantID { get; set; }
        public int AcsBadgeTypeID { get; set; }
        public int AcsBadgeClassificationID { get; set; }
        public string AcsBadgeTypeName { get; set; }
        public string AcsBadgeClassificationName { get; set; }
        public string TenantName { get; set; }

        public bool AcsBadgeAssigned { get; set; }
        public bool? AcsUserBadgeActive { get; set; }
        public int? AcsUserBadgeRevalHours { get; set; }
        public string AcsUserBadgeDateStart { get; set; }
        public string AcsUserBadgeDateEnd { get; set; }

        public int RowNum { get; set; }

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }
    }
}
