using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AuthUserFunction
    {
        public int RoleID { get; set; }

        public int AuthTagID { get; set; }
        public string AuthTagName { get; set; }

        public int AuthEntityID { get; set; }
        public string AuthEntityName { get; set; }
        public int AuthEntityTypeID { get; set; }
        public string AuthEntityType { get; set; }

        public int AuthFunctionID { get; set; }
        public string AuthFunctionName { get; set; }
        public int AuthFunctionTypeID { get; set; }
        
    }
}
