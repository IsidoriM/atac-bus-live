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

namespace Landscape.Streaming.Controllers
{
    [RoutePrefix("ViewCam")]
    public class ViewCamController : ApiController
    {
        [HttpGet, Route("ViewCamGet/{ViewID}")]
        public HttpResponseMessage ViewCamGet(int ViewID)
        {
            try
            {
                List<ViewCam> result;
                ViewCam_BLL ViewCam_bll = new ViewCam_BLL();
                result = ViewCam_bll.ViewCamGet(ViewID);
                ViewCam_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ViewCam.ViewCamGet: " + e.Message, "ViewCamGet", "ViewCam", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ViewCam.ViewCamGet: " + e.Message, "ViewCamGet", "ViewCam", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("ViewCamUpd")]
        public HttpResponseMessage ViewCamUpd(ViewCam Item)
        {
            try
            {
                Int32 result;
                ViewCam_BLL ViewCam_bll = new ViewCam_BLL();
                result = ViewCam_bll.ViewCamUpd(Item);
                ViewCam_bll.CloseConnection();
                EventsHub.NotifyStreamChange();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ViewCam.ViewCamUpd: " + e.Message, "ViewCamUpd", "ViewCam", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ViewCam.ViewCamUpd: " + e.Message, "ViewCamUpd", "ViewCam", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("ViewCamDel/{ViewCamID}")]
        public HttpResponseMessage ViewCamDel(int ViewCamID)
        {
            try
            {
                Int32 result;
                ViewCam_BLL ViewCam_bll = new ViewCam_BLL();
                result = ViewCam_bll.ViewCamDel(ViewCamID);
                ViewCam_bll.CloseConnection();
                EventsHub.NotifyStreamChange();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ViewCam.ViewCamDel: " + e.Message, "ViewCamDel", "ViewCam", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ViewCam.ViewCamDel: " + e.Message, "ViewCamDel", "ViewCam", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}