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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AlertAction.AlertActionGet: " + e.Message, "AlertActionGet", "AlertAction", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AlertAction.AlertActionGet: " + e.Message, "AlertActionGet", "AlertAction", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AlertAction.AlertActionUpd: " + e.Message, "AlertActionUpd", "AlertAction", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AlertAction.AlertActionUpd: " + e.Message, "AlertActionUpd", "AlertAction", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AlertAction.AlertActionDel: " + e.Message, "AlertActionDel", "AlertAction", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AlertAction.AlertActionDel: " + e.Message, "AlertActionDel", "AlertAction", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
