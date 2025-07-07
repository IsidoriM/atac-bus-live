using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AuditTrail
    {
        public int AuditTrailID { get; set; }
        public int AuditTrailTypeID { get; set; }
        public int AuditTrailUserID { get; set; }
        public string AuditTrailUserName { get; set; }
        public string AuditTrailUserGivenName { get; set; }
        public string AuditTrailUserSurname { get; set; }
        public string AuditTrailIPAddress { get; set; }
        public DateTime AuditTrailDate { get; set; }
        public string AuditTrailController { get; set; }
        public int AuditTrailEntityID { get; set; }
        public string AuditTrailEntityName { get; set; }
        public string AuditTrailFunction { get; set; }
        public int AuditTrailTenantID { get; set; }
        public string AuditTrailItemName { get; set; }
        public int AuditTrailItemID { get; set; }
        public int AuditTrailActionTypeID { get; set; }
        public string AuditTrailMessage { get; set; }
        public string @AuditTrailSessionID { get; set; }
    }
}
