using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AuditTrailFilter
{
    public class AuditTrailFilterResultDTO
    {
        public int AuditTrailID { get; set; }
        public int AuditTrailTypeID { get; set; }
        public string AuditTrailTypeName { get; set; }
        public string AuditTrailUserName { get; set; }
        public string AuditTrailUserGivenName { get; set; }
        public string AuditTrailUserSurname { get; set; }
        public string AuditTrailIPAddress { get; set; }
        public string AuditTrailDate { get; set; }

        public string AuditTrailController { get; set; }
        public string AuditTrailFunction { get; set; }

        public int AuditTrailEntityID { get; set; }
        public string AuditTrailEntityName { get; set; }
        public int AuditTrailActionTypeID { get; set; }
        public string AuditTrailActionTypeName { get; set; }

        public int? AuditTrailTenantID { get; set; }                 
        public string AuditTrailTenantName { get; set; }            

        public string AuditTrailGroupID { get; set; }

        public string AuditTrailMessage { get; set; }
        
        public int RowNum { get; set; }

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }
    }
}
