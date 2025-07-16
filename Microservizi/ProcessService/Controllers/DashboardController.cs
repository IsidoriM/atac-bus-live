using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML.Dashboard;
using Landscape.DB.DML.Dashboard.Request;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("Dashboard")]
    public class DashboardController : ApiController
    {
        [HttpGet, Route("DashAcsUsersTenantStatsGet/{UserID}")]
        public HttpResponseMessage DashAcsUsersTenantStatsGet(int UserID)
        {
            Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

            try
            {
                List<DashboardStatsUsersTenant> result;
                result = dashboard_BLL.DashAcsUsersTenantStatsGet(UserID);
                return Request.CreateResponse(HttpStatusCode.OK, result);

            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (dashboard_BLL != null)
                    dashboard_BLL.CloseConnection();
            }

        }

        [HttpGet, Route("DashAcsUserCountByTenantGet/{UserID}")]
        public HttpResponseMessage DashAcsUserCountByTenantGet(int UserID)
        {
            Dashboard_BLL dashboard_BLL = new Dashboard_BLL();
            try
            {
                List<DashboardStatsAcsUser> result;
                result = dashboard_BLL.DashAcsUserCountByTenantGet(UserID);
                
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
            finally
            {
                if (dashboard_BLL != null)
                    dashboard_BLL.CloseConnection();
            }
        }

        [HttpGet, Route("DashSiteAndSubByTenantGet/{UserID}/{TenantID}")]
        public HttpResponseMessage DashSiteAndSubByTenantGet(int UserID, int TenantID)
        {
            Dashboard_BLL dashboard_BLL = new Dashboard_BLL();
            try
            {
                List<DashboardStatsSite> result;
                result = dashboard_BLL.DashSiteAndSubByTenantGet(UserID, TenantID);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (dashboard_BLL != null)
                    dashboard_BLL.CloseConnection();
            }
        }

        [HttpGet, Route("DashCountInfoForDashboardGet/{UserID}")]
        public HttpResponseMessage DashCountInfoForDashboardGet(int UserID)
        {
            Dashboard_BLL dashboard_BLL = new Dashboard_BLL();
            try
            {
                DashboardStatsCountInfo result = dashboard_BLL.DashCountInfoForDashboardGet(UserID);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (dashboard_BLL != null)
                    dashboard_BLL.CloseConnection();
            }
        }

        [HttpPost, Route("DashUserLoginHistoryGet")]
        public HttpResponseMessage DashUserLoginHistoryGet([FromBody] DashUserLoginHistoryRequestWithUser request)
        {
            Dashboard_BLL dashboard_BLL = new Dashboard_BLL();
            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                List<DashboardStatsUserLoginHistory> result = dashboard_BLL.DashUserLoginHistoryGet(
                        request.UserID,
                        request.Param.StartDate,
                        request.Param.EndDate
                    );

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (dashboard_BLL != null)
                    dashboard_BLL.CloseConnection();
            }
        }

        [HttpGet, Route("DashDeviceCountByTenantGet/{UserID}/{TenantID}")]
        public HttpResponseMessage DashDeviceCountByTenantGet(int UserID, int TenantID)
        {
            Dashboard_BLL dashboard_BLL = new Dashboard_BLL();
            try
            {
                List<DashDeviceCountByTenant> result = dashboard_BLL.DashDeviceCountByTenantGet(UserID, TenantID);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (dashboard_BLL != null)
                    dashboard_BLL.CloseConnection();
            }

        }

        [HttpPost, Route("DashTenantAccessHistoryGet")]
        public HttpResponseMessage DashTenantAccessHistoryGet([FromBody] DashTenantAccessHistoryRequestWithUser request)
        {
            Dashboard_BLL dashboard_BLL = new Dashboard_BLL();
            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                List<DashTenantAccessHistory> accessHistory = dashboard_BLL.DashTenantAccessHistoryGet(
                    request.UserID,
                    request.Param.TenantID,
                    request.Param.StartDate,
                    request.Param.EndDate
                );

                return Request.CreateResponse(HttpStatusCode.OK, accessHistory);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (dashboard_BLL != null)
                    dashboard_BLL.CloseConnection();
            }
        }

    }
}