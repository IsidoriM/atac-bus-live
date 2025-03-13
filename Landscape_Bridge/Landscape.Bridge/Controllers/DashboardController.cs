using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Landscape.Server;

namespace Landscape.Bridge.Controllers
{
    [RoutePrefix("Dashboard")]
    public class DashboardController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("UsersTenantStatsGet")]
        public HttpResponseMessage UsersTenantStatsGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/UsersTenantStatsGet/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("AcsUserCountByTenantGet")]
        public HttpResponseMessage AcsUserCountByTenantGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/AcsUserCountByTenantGet/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("SiteAndSubByTenantGet/{TenantID}")]
        public HttpResponseMessage SiteAndSubByTenantGetAsync(int TenantID)
        {
            string command = core.getUrl($"Dashboard/SiteAndSubByTenantGet/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("CountInfoForDashboardGet")]
        public HttpResponseMessage CountInfoForDashboardGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/CountInfoForDashboardGet/{UserID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}