using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard.Request
{
    public class DashUserLoginHistoryRequestWithUser
    {
        public DashUserLoginHistoryRequest Param { get; set; }

        public int UserID { get; set; }
    }
}
