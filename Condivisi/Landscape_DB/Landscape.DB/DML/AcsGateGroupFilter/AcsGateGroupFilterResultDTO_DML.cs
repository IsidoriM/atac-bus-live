using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsGateGroupFilter
{
    public class AcsGateGroupFilterResultDTO
    {
        public int AcsGateGroupID { get; set; }
        public string AcsGateGroupName { get; set; }
        public int? AcsGateGroupLocationID { get; set; } 

        public string LocationName { get; set; }
        public int? LocationSiteID { get; set; } 
        public string SiteName { get; set; }
        public int? CityID { get; set; } 
        public string CityName { get; set; }
        public int? ProvinceID { get; set; } 
        public string ProvinceName { get; set; }
        public int? RegionID { get; set; } 
        public string RegionName { get; set; }

        public string TenantName { get; set; }
        public int TenantID { get; set; } 

        public int RowNum { get; set; }

        public int _TotalCount { get; set; }
        public int _TotalPages { get; set; }
    }
}
