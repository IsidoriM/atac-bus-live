using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.CategoryFilter
{
    public class AcsCategoryFilterResultDTO
    {
        public int AcsCategoryID { get; set; }
        public string AcsCategoryName { get; set; }
        public string AcsCategoryDateStart { get; set; }
        public string AcsCategoryDateEnd { get; set; }
        public bool AcsCategoryFreeAccess { get; set; } 
        public string AcsCategoryColor { get; set; }
        public string TenantName { get; set; }
        public int TenantID { get; set; }

        public int RowNum { get; set; }
        public int _TotalCount { get; set; }
        public int _TotalPages { get; set; }
    }
}
