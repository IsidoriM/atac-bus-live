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
        [HttpGet, Route("StatusAlertGet/{SiteID}/{UserID}")]
        public HttpResponseMessage StatusAlertGet(int SiteID, int UserID)
        {
            try
            {
                
                List<StatusAlert> result;
                StatusAlert_BLL StatusAlert_bll = new StatusAlert_BLL();
               // result = StatusAlert_bll.StatusAlertGet(SiteID);
                result = StatusAlert_bll.StatusAlertGet(UserID);
                StatusAlert_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

    }
}
