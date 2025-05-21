using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.SiteFilter
{
    public class SiteFilter
    {
        public int? SiteID { get; set; }
        public string SiteName { get; set; }

        public List<int> TenantIDs { get; set; }  // Area Territoriale (Tenant multipli)

        public int? RegionID { get; set; }
        public int? ProvinceID { get; set; }
        public int? CityID { get; set; }
        public int? SiteSubtypeID { get; set; }
        public string EnelSaitID { get; set; }
        public string EnelSourceID { get; set; }

        // Ordinamento dinamico
        public string OrderByField { get; set; } = "SiteName";
        public string OrderByDir { get; set; } = "ASC";

        // Paginazione
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        // Output della paginazione
        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }

        // Costruttore
        public SiteFilter()
        {
            TenantIDs = new List<int>();
        }
    }
}
