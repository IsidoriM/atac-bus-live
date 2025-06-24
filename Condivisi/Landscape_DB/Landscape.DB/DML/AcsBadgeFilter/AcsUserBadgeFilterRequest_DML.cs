using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsBadgeFilter
{
    public class AcsUserBadgeFilterRequest
    {
        public int UserID { get; set; }
        public AcsUserBadgeFilter Param { get; set; }
    }
}
