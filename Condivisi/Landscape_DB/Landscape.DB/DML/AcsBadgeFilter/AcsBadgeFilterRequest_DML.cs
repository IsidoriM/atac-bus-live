using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsBadgeFilter
{
    public class AcsBadgeFilterRequest
    {
        public int UserID { get; set; }
        public AcsBadgeFilter Param { get; set; }
    }
}
