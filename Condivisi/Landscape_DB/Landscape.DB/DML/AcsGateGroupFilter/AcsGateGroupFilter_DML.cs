using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsGateGroupFilter
{
    public class AcsGateGroupFilter
    {
        public int UserID { get; set; } 
        public List<int> TenantIDs { get; set; } 
        public string TenantName { get; set; }
        public string AcsGateGroupName { get; set; }
        public int? AcsGateGroupID { get; set; }
        //public int? ProvinceID { get; set; }
        //public int? RegionID { get; set; }

        public List<int> ProvinceIDs { get; set; }    
        public List<int> RegionIDs { get; set; }      

        public int? AcsGateGroupLocationID { get; set; }
        public string LocationName { get; set; }

        public string OrderByField { get; set; } = "AcsGateGroupName";
        public string OrderByDir { get; set; } = "ASC";

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }

        
        public AcsGateGroupFilter()
        {
            TenantIDs = new List<int>();
        }
    }
}
