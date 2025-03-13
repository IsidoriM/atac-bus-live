using System;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;
using Landscape.DB.DML.Dashboard;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("Dashboard")]
    public class DashboardController : ApiController
    {
        [HttpGet, Route("UsersTenantStatsGet/{UserID}")]
        public HttpResponseMessage UsersTenantStatsGet(int UserID)
        {
            try
            {
                List<DashboardStatsUsersTenant> result;
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                result = dashboard_BLL.UsersTenantStatsGet(UserID);
                dashboard_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);

            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.UsersTenantStatsGet: " + ex.Message, "UsersTenantStatsGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));

            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.UsersTenantStatsGet: " + ex.Message, "UsersTenantStatsGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));

            }

        }

        [HttpGet, Route("AcsUserCountByTenantGet/{UserID}")]
        public HttpResponseMessage AcsUserCountByTenantGet(int UserID)
        {
            try
            {
                List<DashboardStatsAcsUser> result;
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                result = dashboard_BLL.AcsUserCountByTenantGet(UserID);
                dashboard_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.AcsUserCountByTenantGet: " + ex.Message, "AcsUserCountByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.AcsUserCountByTenantGet: " + ex.Message, "AcsUserCountByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("SiteAndSubByTenantGet/{TenantID}")]
        public HttpResponseMessage SiteAndSubByTenantGet(int TenantID)
        {
            try
            {
                List<DashboardStatsSite> result;
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                result = dashboard_BLL.SiteAndSubByTenantGet(TenantID);
                dashboard_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.SiteAndSubByTenantGet: " + ex.Message, "SiteAndSubByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.SiteAndSubByTenantGet: " + ex.Message, "SiteAndSubByTenantGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("CountInfoForDashboardGet/{UserID}")]
        public HttpResponseMessage CountInfoForDashboardGet(int UserID)
        {
            try
            {
                Dashboard_BLL dashboard_BLL = new Dashboard_BLL();

                DashboardStatsCountInfo result = dashboard_BLL.CountInfoForDashboardGet(UserID);
               
                dashboard_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL Dashboard.CountInfoForDashboardGet: " + ex.Message, "CountInfoForDashboardGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR Dashboard.CountInfoForDashboardGet: " + ex.Message, "CountInfoForDashboardGet", "Dashboard", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

    }
}