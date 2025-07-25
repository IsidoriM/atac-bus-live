using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.AuditTrailFilter
{
    public class AuditTrailFilter
    {
        public int? AuditTrailID { get; set; }
        public List<int> AuditTrailTypeIDs { get; set; }
        public string AuditTrailUserName { get; set; }
        public string AuditTrailUserGivenName { get; set; }
        public string AuditTrailUserSurname { get; set; }
        public string AuditTrailIPAddress { get; set; }
        public string AuditTrailDateStart { get; set; }
        public string AuditTrailDateEnd { get; set; }

        public string AuditTrailController { get; set; }      
        public string AuditTrailFunction { get; set; }        
        public string AuditTrailGroupID { get; set; }         

        public List<int> AuditTrailEntityIDs { get; set; }
        public List<int> AuditTrailActionTypeIDs { get; set; }
        public List<int> AuditTrailTenantIDs { get; set; } 

        public string OrderByField { get; set; } = "AuditTrailDate";
        public string OrderByDir { get; set; } = "DESC";

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }
        public AuditTrailFilter() 
        {
            AuditTrailTypeIDs = new List<int>();
            AuditTrailEntityIDs = new List<int>();
            AuditTrailActionTypeIDs = new List<int>();
            AuditTrailTenantIDs = new List<int>();
        }
    }
}
