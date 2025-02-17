using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.CurrentDeviceStatus.Controllers
{
    [RoutePrefix("StatusAlert")]
    public class StatusAlertController : ApiController
    {
        [HttpGet, Route("StatusAlertGet/{SiteID}/{TenantID}")]
        public HttpResponseMessage StatusAlertGet(int SiteID, int TenantID)
        {
            try
            {
                
                List<StatusAlert> result;
                StatusAlert_BLL StatusAlert_bll = new StatusAlert_BLL();
               // result = StatusAlert_bll.StatusAlertGet(SiteID);
                result = StatusAlert_bll.StatusAlertGet(TenantID);
                StatusAlert_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL StatusAlert.StatusAlertGet: " + e.Message, "StatusAlertGet", "StatusAlert", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatusAlert.StatusAlertGet: " + e.Message, "StatusAlertGet", "StatusAlert", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

    }
}
