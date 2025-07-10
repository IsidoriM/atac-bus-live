using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AuthFunctionEntity
    {
        public string AuthFunctionName { get; set; }
        public string AuthEntityName { get; set; }

        public AuthFunctionEntity()
        {

        }

        public AuthFunctionEntity(string authFunctionName, string authEntityName)
        {
            AuthFunctionName = authFunctionName;
            AuthEntityName = authEntityName;
        }
    }
}