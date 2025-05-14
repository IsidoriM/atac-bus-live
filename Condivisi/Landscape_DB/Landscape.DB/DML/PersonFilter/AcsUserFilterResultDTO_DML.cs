using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsUserFilterResultDTO
    {
        public int AcsUserID { get; set; }
        public string AcsUserName { get; set; }
        public string AcsUserLastName { get; set; }
        public string AcsUserBirthDate { get; set; }
        public string AcsUserBirthPlace { get; set; }
        public string AcsUserFiscalCode { get; set; }
        public string AcsUserDocumentNumber { get; set; }
        public string AcsUserNote { get; set; }
        public string AcsUserEmail { get; set; }
        public string AcsUserPhone { get; set; }
        public int AcsUserTenantID { get; set; }
        public string AcsUserIdentCode { get; set; }
        public int? AcsUserCompanyID { get; set; }
        public string AcsCompanyName { get; set; }
        public int? AcsUserRoleID { get; set; }
        public int? AcsUserTypeID { get; set; }
        public string AcsUserOperUnit { get; set; }
        public int? GenderID { get; set; }
        public string GenderName { get; set; }
        public string AcsUserTypeName { get; set; }
        public string TenantCodTerr { get; set; }
        public string TenantName { get; set; }
        public string AcsUserStartWorkDate { get; set; } 
        public string AcsUserEndWorkDate { get; set; }   
        public int RowNum { get; set; }
    }
}
