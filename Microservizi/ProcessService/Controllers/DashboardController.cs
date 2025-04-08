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
            try
            {
                List<DashboardStatsUsersTenant> result;
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                result = dashboard_BLL.DashAcsUsersTenantStatsGet(UserID);
                dashboard_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);

            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.DashUsersTenantStatsGet: " + ex.Message, "DashUsersTenantStatsGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));

            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.DashUsersTenantStatsGet: " + ex.Message, "DashUsersTenantStatsGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));

            }

        }

        [HttpGet, Route("DashAcsUserCountByTenantGet/{UserID}")]
        public HttpResponseMessage DashAcsUserCountByTenantGet(int UserID)
        {
            try
            {
                List<DashboardStatsAcsUser> result;
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                result = dashboard_BLL.DashAcsUserCountByTenantGet(UserID);
                dashboard_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.DashAcsUserCountByTenantGet: " + ex.Message, "DashAcsUserCountByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.DashAcsUserCountByTenantGet: " + ex.Message, "DashAcsUserCountByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("DashSiteAndSubByTenantGet/{UserID}/{TenantID}")]
        public HttpResponseMessage DashSiteAndSubByTenantGet(int UserID, int TenantID)
        {
            try
            {
                List<DashboardStatsSite> result;
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                result = dashboard_BLL.DashSiteAndSubByTenantGet(UserID, TenantID);
                dashboard_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.DashSiteAndSubByTenantGet: " + ex.Message, "DashSiteAndSubByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.DashSiteAndSubByTenantGet: " + ex.Message, "DashSiteAndSubByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("DashCountInfoForDashboardGet/{UserID}")]
        public HttpResponseMessage DashCountInfoForDashboardGet(int UserID)
        {
            try
            {
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                DashboardStatsCountInfo result = dashboard_BLL.DashCountInfoForDashboardGet(UserID);

                dashboard_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.DashCountInfoForDashboardGet: " + ex.Message, "DashCountInfoForDashboardGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.DashCountInfoForDashboardGet: " + ex.Message, "DashCountInfoForDashboardGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("DashUserLoginHistoryGet")]
        public HttpResponseMessage DashUserLoginHistoryGet([FromBody] DashUserLoginHistoryRequestWithUser request)
        {
            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                List<DashboardStatsUserLoginHistory> result = dashboard_BLL.DashUserLoginHistoryGet(
                        request.UserID,
                        request.Param.StartDate,
                        request.Param.EndDate
                    );

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)

            {
                Log.WriteError("ERROR SQL Dashboard.DashUserLoginHistoryGet: " + ex.Message, "DashUserLoginHistoryGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.DashUserLoginHistoryGet: " + ex.Message, "DashUserLoginHistoryGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("DashDeviceCountByTenantGet/{UserID}/{TenantID}")]
        public HttpResponseMessage DashDeviceCountByTenantGet(int UserID, int TenantID)
        {
            try
            {
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();
                List<DashDeviceCountByTenant> result = dashboard_BLL.DashDeviceCountByTenantGet(UserID, TenantID);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.DashDeviceCountByTenantGet: " + ex.Message, "DashDeviceCountByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.DashDeviceCountByTenantGet: " + ex.Message, "DashDeviceCountByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("DashTenantAccessHistoryGet")]
        public HttpResponseMessage DashTenantAccessHistoryGet([FromBody] DashTenantAccessHistoryRequestWithUser request)
        {
            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                List<DashTenantAccessHistory> accessHistory = dashboard_BLL.DashTenantAccessHistoryGet(
                    request.UserID,
                    request.Param.TenantID,
                    request.Param.StartDate,
                    request.Param.EndDate
                );

                return Request.CreateResponse(HttpStatusCode.OK, accessHistory);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.DashTenantAccessHistoryGet: " + ex.Message, "DashTenantAccessHistoryGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.DashTenantAccessHistoryGet: " + ex.Message, "DashTenantAccessHistoryGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

    }
}