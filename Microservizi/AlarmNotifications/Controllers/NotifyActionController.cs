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

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyAction")]
    public class NotifyActionController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyActionGet")]
        public HttpResponseMessage NotifyActionGet()
        {
            try
            {
                List<NotifyAction> result;
                NotifyAction_BLL NotifyAction_bll = new NotifyAction_BLL();
                result = NotifyAction_bll.NotifyActionGet();
                NotifyAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyActionLevelGet/{NotifyLevelID}")]
        public HttpResponseMessage NotifyActionLevelGet(int NotifyLevelID)
        {
            try
            {
                List<NotifyAction> result;
                NotifyAction_BLL NotifyAction_bll = new NotifyAction_BLL();
                result = NotifyAction_bll.NotifyActionLevelGet(NotifyLevelID);
                NotifyAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("NotifyActionLevelUpd")]
        public HttpResponseMessage NotifyActionLevelUpd(NotifyActionLevelParam Params)
        {
            try
            {
                Int32 result;
                NotifyAction_BLL NotifyAction_bll = new NotifyAction_BLL();
                result = NotifyAction_bll.NotifyActionLevelUpd(Params);
                NotifyAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}