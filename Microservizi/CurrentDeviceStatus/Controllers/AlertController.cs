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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Alert.AlertGet: " + e.Message, "AlertGet", "Alert", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Alert.AlertGet: " + e.Message, "AlertGet", "Alert", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Alert.AlertUpd: " + e.Message, "AlertUpd", "Alert", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Alert.AlertUpd: " + e.Message, "AlertUpd", "Alert", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Alert.AlertDel: " + e.Message, "AlertDel", "Alert", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Alert.AlertDel: " + e.Message, "AlertDel", "Alert", "Landscape.CurrentDeviceStatus", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}
