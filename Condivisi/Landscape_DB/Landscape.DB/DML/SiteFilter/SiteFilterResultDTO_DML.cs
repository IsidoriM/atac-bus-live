using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.SiteFilter
{
    public class SiteFilterResultDTO
    {
        public int SiteID { get; set; }
        public string SiteName { get; set; }
        public string SiteDescr { get; set; }
        public string SiteGeoPos { get; set; }
        public double? SiteLatitude { get; set; }
        public double? SiteLongitude { get; set; }
        public string EnelSaitID { get; set; }
        public string EnelSourceID { get; set; }

        public string SiteAddress { get; set; }

        public int? SiteSubtypeID { get; set; }
        public int? SiteTypeID { get; set; }
        public string SiteSubtypeName { get; set; }
        public string SiteTypeName { get; set; }

        public int? TenantID { get; set; }
        public string TenantName { get; set; }

        public int? RegionID { get; set; }
        public string RegionName { get; set; }
        public int? ProvinceID { get; set; }
        public string ProvinceName { get; set; }
        public int? CityID { get; set; }
        public string CityName { get; set; }

        public int RowNum { get; set; } 

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }
    }
}
