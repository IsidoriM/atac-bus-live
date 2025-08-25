using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsBadgeFilter
{
    public class AcsUserBadgeFilterResultDTO
    {
        public int AcsUserBadgeID { get; set; }
        public int AcsUserID { get; set; }
        public int AcsBadgeID { get; set; }

        public string AcsUserBadgeDateStart { get; set; }
        public string AcsUserBadgeDateEnd { get; set; }
        public bool? AcsUserBadgeActive { get; set; }

        public string AcsCompanyName { get; set; }

        public string AcsUserName { get; set; }
        public string AcsUserLastName { get; set; }
        public string AcsUserFiscalCode { get; set; }

        public string AcsBadgeCode { get; set; }
        public string AcsBadgeSN { get; set; }

        public string TenantName { get; set; }

        public int RowNum { get; set; }

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }
    }
}
