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
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Dashboard/DashAcsUsersTenantStatsGet/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashAcsUserCountByTenantGet")]
        public HttpResponseMessage DashAcsUserCountByTenantGetAsync()
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Dashboard/DashAcsUserCountByTenantGet/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashSiteAndSubByTenantGet/{TenantID}")]
        public HttpResponseMessage DashSiteAndSubByTenantGetAsync(int TenantID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Dashboard/DashSiteAndSubByTenantGet/{UserID.ToString()}/{TenantID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashCountInfoForDashboardGet")]
        public HttpResponseMessage DashCountInfoForDashboardGetAsync()
        {
            

            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Dashboard/DashCountInfoForDashboardGet/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpPost, Route("DashUserLoginHistoryGet")]
        public HttpResponseMessage DashUserLoginHistoryGetAsync(DashUserLoginHistoryRequest param)
        {

            try
            {
                DashUserLoginHistoryRequestWithUser request = new DashUserLoginHistoryRequestWithUser()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<DashUserLoginHistoryRequestWithUser>(request);

                string command = core.getUrl($"Dashboard/DashUserLoginHistoryGet");
                return this.CallPost(command, parameter);
            }


            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }
            

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpGet, Route("DashDeviceCountByTenantGet/{TenantID}")]
        public HttpResponseMessage DashDeviceCountByTenantGetAsync(int TenantID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Dashboard/DashDeviceCountByTenantGet/{UserID.ToString()}/{TenantID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpPost, Route("DashTenantAccessHistoryGet")]
        public HttpResponseMessage DashTenantAccessHistoryGet(DashTenantAccessHistoryRequest param)
        {
            try
            {
                DashTenantAccessHistoryRequestWithUser request = new DashTenantAccessHistoryRequestWithUser()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<DashTenantAccessHistoryRequestWithUser>(request);

                string command = core.getUrl("Dashboard/DashTenantAccessHistoryGet");

                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
            
        }
    }
}