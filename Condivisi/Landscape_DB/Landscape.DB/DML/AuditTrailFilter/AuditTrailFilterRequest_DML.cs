using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AuditTrailFilter
{
    public class AuditTrailFilterRequest
    {
        public int UserID { get; set; }
        public AuditTrailFilter Param { get; set; }
    }
}
