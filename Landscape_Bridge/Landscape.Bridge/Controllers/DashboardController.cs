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
using CallingClasses;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace Landscape.Bridge.Controllers
{
    [RoutePrefix("Dashboard")]
    public class DashboardController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashUsersTenantStatsGet")]
        public HttpResponseMessage DashUsersTenantStatsGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/DashUsersTenantStatsGet/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashAcsUserCountByTenantGet")]
        public HttpResponseMessage DashAcsUserCountByTenantGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/DashAcsUserCountByTenantGet/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashSiteAndSubByTenantGet/{TenantID}")]
        public HttpResponseMessage DashSiteAndSubByTenantGetAsync(int TenantID)
        {
            string command = core.getUrl($"Dashboard/DashSiteAndSubByTenantGet/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashCountInfoForDashboardGet")]
        public HttpResponseMessage DashCountInfoForDashboardGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/DashCountInfoForDashboardGet/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashUserLoginHistoryGet/{UserID}/{TopN}")]
        public HttpResponseMessage DashUserLoginHistoryGet(int TopN)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/DashUserLoginHistoryGet/{UserID.ToString()}/{TopN.ToString()}");
            return bridge.CallGet(command);
        }
    }
}