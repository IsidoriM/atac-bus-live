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
    [RoutePrefix("Alert")]
    public class AlertController : ApiController
    {
        [HttpGet, Route("AlertGet/{AlertID}/{AlertSiteID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AlertGet(int AlertID, int AlertSiteID, int PageNumber, int PageSize)
        {
            try
            {
                List<Alert> result;
                Alert_BLL Alert_bll = new Alert_BLL();
                result = Alert_bll.AlertGet(AlertID, AlertSiteID, PageNumber, PageSize);
                Alert_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AlertUpd")]
        public HttpResponseMessage AlertUpd(Alert Item)
        {
            try
            {
                Int32 result;
                Alert_BLL Alert_bll = new Alert_BLL();
                result = Alert_bll.AlertUpd(Item);
                Alert_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("AlertDel/{AlertID}")]
        public HttpResponseMessage AlertDel(int AlertID)
        {
            try
            {
                Int32 result;
                Alert_BLL Alert_bll = new Alert_BLL();
                result = Alert_bll.AlertDel(AlertID);
                Alert_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}
