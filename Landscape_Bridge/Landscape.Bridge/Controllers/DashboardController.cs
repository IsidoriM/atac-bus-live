using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.DB.DML.Dashboard.Request;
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
        [HttpGet, Route("DashAcsUsersTenantStatsGet")]
        public HttpResponseMessage DashAcsUsersTenantStatsGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/DashAcsUsersTenantStatsGet/{UserID.ToString()}");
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
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/DashSiteAndSubByTenantGet/{UserID.ToString()}/{TenantID.ToString()}");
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
        [HttpPost, Route("DashUserLoginHistoryGet")]
        public HttpResponseMessage DashUserLoginHistoryGetAsync(DashUserLoginHistoryRequest param)
        {

            DashUserLoginHistoryRequestWithUser request = new DashUserLoginHistoryRequestWithUser()
            {
                Param = param,
                UserID = Global.GetCurrentUserID(this)
            };

            StringContent parameter = core.Content<DashUserLoginHistoryRequestWithUser>(request);

            string command = core.getUrl($"Dashboard/DashUserLoginHistoryGet");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashDeviceCountByTenantGet/{TenantID}")]
        public HttpResponseMessage DashDeviceCountByTenantGetAsync(int TenantID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Dashboard/DashDeviceCountByTenantGet/{UserID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpPost, Route("DashTenantAccessHistoryGet")]
        public HttpResponseMessage DashTenantAccessHistoryGet(DashTenantAccessHistoryRequest param)
        {
            DashTenantAccessHistoryRequestWithUser request = new DashTenantAccessHistoryRequestWithUser()
            {
                Param = param,
                UserID = Global.GetCurrentUserID(this)
            };

            StringContent parameter = core.Content<DashTenantAccessHistoryRequestWithUser>(request);

            string command = core.getUrl("Dashboard/DashTenantAccessHistoryGet");

            return bridge.CallPost(command, parameter);
            
        }
    }
}