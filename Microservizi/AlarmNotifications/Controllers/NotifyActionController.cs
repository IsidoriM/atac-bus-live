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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyAction.NotifyActionGet: " + e.Message, "NotifyActionGet", "NotifyAction", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyAction.NotifyActionGet: " + e.Message, "NotifyActionGet", "NotifyAction", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyAction.NotifyActionLevelGet: " + e.Message, "NotifyActionLevelGet", "NotifyAction", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyAction.NotifyActionLevelGet: " + e.Message, "NotifyActionLevelGet", "NotifyAction", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyAction.NotifyActionLevelUpd: " + e.Message, "NotifyActionLevelUpd", "NotifyAction", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyAction.NotifyActionLevelUpd: " + e.Message, "NotifyActionLevelUpd", "NotifyAction", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}