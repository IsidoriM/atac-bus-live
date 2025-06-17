using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.CategoryFilter
{
    public class AcsCategoryFilterRequest
    {
        public int UserID { get; set; }
        public AcsCategoryFilter Param { get; set; }
    }
}
