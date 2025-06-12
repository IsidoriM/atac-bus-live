using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.CategoryFilter
{
    public class AcsCategoryFilter
    {
        public int UserID { get; set; }
        public List<int> TenantIDs { get; set; } 

        public int? AcsCategoryID { get; set; }
        public string AcsCategoryName { get; set; }
        public string AcsCategoryDateStart { get; set; }
        public string AcsCategoryDateEnd { get; set; }
        public bool? AcsCategoryFreeAccess { get; set; }
        public string TenantName { get; set; }

        public string OrderByField { get; set; } = "AcsCategoryName"; 
        public string OrderByDir { get; set; } = "ASC"; 

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;


        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }

        public AcsCategoryFilter()
        {
            TenantIDs = new List<int>();
        }
    }
}
