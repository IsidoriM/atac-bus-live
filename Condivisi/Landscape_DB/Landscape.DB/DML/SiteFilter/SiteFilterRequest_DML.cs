using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.SiteFilter
{
    public class SiteFilterRequest
    {
        public int UserID { get; set; }  
        public SiteFilter Param { get; set; }
    }
}
