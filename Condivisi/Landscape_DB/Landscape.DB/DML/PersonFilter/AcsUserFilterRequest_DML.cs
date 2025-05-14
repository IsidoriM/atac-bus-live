using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.PersonFilter
{
    public class AcsUserFilterRequest
    {
        public int UserID { get; set; } 
        public AcsUserFilter Param { get; set; }
    }
}
