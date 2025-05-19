using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.DeviceFilter
{
    public class DeviceFilterRequest
    {
        public int UserID { get; set; }    
        public DeviceFilter Param { get; set; }
    }
}
