using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard.Request
{
    public class DashTenantAccessHistoryRequestWithUser
    {
        public DashTenantAccessHistoryRequest Param { get; set; }
        public int UserID { get; set; }
    }
}
