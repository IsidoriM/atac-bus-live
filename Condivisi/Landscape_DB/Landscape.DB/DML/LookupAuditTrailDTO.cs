using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class LookupAuditTrailDTO
    {
        public List<AuditTrailTypeDto> AuditTrailTypes { get; set; }
        public List<AuditTrailEntityDto> AuditTrailEntities { get; set; }
        public List<AuditTrailActionTypeDto> AuditTrailActionTypes { get; set; }
    }

    public class AuditTrailTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
    }

    public class AuditTrailEntityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
    }

    public class AuditTrailActionTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
    }
    
}
