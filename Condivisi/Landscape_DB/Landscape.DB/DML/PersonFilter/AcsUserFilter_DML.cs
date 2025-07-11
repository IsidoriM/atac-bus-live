using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsUserFilter
    {
        public int? AcsUserID { get; set; }

        public string AcsUserName { get; set; }

        public string AcsUserLastName { get; set; }

        public string AcsUserBirthDate { get; set; }
        
        public string AcsUserBirthStartDate { get; set; }        
        
        public string AcsUserBirthEndDate { get; set; }          

        public string AcsUserBirthPlace { get; set; }

        public string AcsUserFiscalCode { get; set; }

        public string AcsUserDocumentNumber { get; set; }

        public string AcsUserNote { get; set; }

        public string AcsUserEmail { get; set; }

        public string AcsUserPhone { get; set; }

        public int? AcsUserTenantID { get; set; }  

        public List<int> AcsUserTenantIDs { get; set; }  

        public string AcsUserIdentCode { get; set; }

        //public int? AcsUserCompanyID { get; set; }

        //public int? AcsUserRoleID { get; set; }

        public List<int> AcsUserCompanyIDs { get; set; }
        public List<int> AcsUserRoleIDs { get; set; }


        public int? AcsUserTypeID { get; set; }

        public string AcsUserOperUnit { get; set; }  // Codice Unità Operativa 

        public int? GenderID { get; set; }

        public string TenantCodTerr { get; set; }  
        public string TenantName { get; set; }
        public string AcsUserStartWorkDate { get; set; }
        public string AcsUserEndWorkDate { get; set; }

        // Ordinamento dinamico
        public string OrderByField { get; set; } = "AcsUserID";

        public string OrderByDir { get; set; } = "ASC";


        // PAGINAZIONE
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        // OUTPUT della paginazione
        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }

        // Costruttore
        public AcsUserFilter()
        {
            AcsUserTenantIDs = new List<int>();
            
            AcsUserCompanyIDs = new List<int>();
            AcsUserRoleIDs = new List<int>();
        }
    }

}
