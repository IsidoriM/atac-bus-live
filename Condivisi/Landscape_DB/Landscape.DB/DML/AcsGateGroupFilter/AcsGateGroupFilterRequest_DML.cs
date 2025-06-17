using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AcsGateGroupFilter
{
    public class AcsGateGroupFilterRequest
    {
        public int UserID { get; set; }
        public AcsGateGroupFilter Param { get; set; }
    }
}
