using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.LocationFilter
{
    public class LocationFilterResultDTO
    {
        public int LocationID { get; set; }
        public string LocationName { get; set; }
        public string LocationDescr { get; set; }
        public int? LocationSiteID { get; set; } 

        public int? LocationPlanID { get; set; }
        public int? ParentLocationID { get; set; }

        public int? SiteID { get; set; }         
        public string SiteName { get; set; }
        public string SiteDescr { get; set; }
        public int? SiteCityID { get; set; }
        public string CityName { get; set; }
        public string EnelSaitID { get; set; }
        public string EnelSourceID { get; set; }

        public int? ProvinceID { get; set; }
        public string ProvinceName { get; set; }
        public int? RegionID { get; set; }
        public string RegionName { get; set; }

        public int? TenantID { get; set; }
        public string TenantName { get; set; }

        public int RowNum { get; set; } 

        public int _TotalCount { get; set; }
        public int _TotalPages { get; set; }
    }
}
