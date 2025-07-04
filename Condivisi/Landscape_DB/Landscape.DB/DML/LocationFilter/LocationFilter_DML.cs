using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.LocationFilter
{
    public class LocationFilter
    {
        public int UserID { get; set; } 
        public int? LocationID { get; set; }
        public string LocationName { get; set; }
        public int? LocationSiteID { get; set; }
        public string SiteName { get; set; }
        public int? SiteCityID { get; set; }

        //public int? ProvinceID { get; set; }
        //public int? RegionID { get; set; }

        public List<int> ProvinceIDs { get; set; }      
        public List<int> RegionIDs { get; set; }        
        public string EnelSaitID { get; set; }
        public string EnelSourceID { get; set; }

        public List<int> TenantIDs { get; set; } 

        public string OrderByField { get; set; } = "LocationName";
        public string OrderByDir { get; set; } = "ASC";

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }

        public LocationFilter()
        {
            TenantIDs = new List<int>();
            ProvinceIDs = new List<int>();   
            RegionIDs = new List<int>();     
        }
    }
}
