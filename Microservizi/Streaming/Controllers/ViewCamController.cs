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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}