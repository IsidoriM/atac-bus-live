using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.LocationFilter
{
    public class LocationFilterRequest
    {
        public int UserID { get; set; }
        public LocationFilter Param { get; set; }
    }
}
