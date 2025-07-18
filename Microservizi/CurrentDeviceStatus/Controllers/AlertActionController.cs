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
    [RoutePrefix("AlertAction")]
    public class AlertActionController : ApiController
    {
        [HttpGet, Route("AlertActionGet/{AlertActionID}/{AlertActionAlertID}")]
        public HttpResponseMessage AlertActionGet(int AlertActionID, int AlertActionAlertID)
        {
            try
            {
                List<AlertAction> result;
                AlertAction_BLL AlertAction_bll = new AlertAction_BLL();
                result = AlertAction_bll.AlertActionGet(AlertActionID, AlertActionAlertID);
                AlertAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AlertActionUpd")]
        public HttpResponseMessage AlertActionUpd(AlertAction Item)
        {
            try
            {
                Int32 result;
                AlertAction_BLL AlertAction_bll = new AlertAction_BLL();
                result = AlertAction_bll.AlertActionUpd(Item);
                AlertAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("AlertActionDel/{AlertActionID}")]
        public HttpResponseMessage AlertActionDel(int AlertActionID)
        {
            try
            {
                Int32 result;
                AlertAction_BLL AlertAction_bll = new AlertAction_BLL();
                result = AlertAction_bll.AlertActionDel(AlertActionID);
                AlertAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}
