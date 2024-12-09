using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("PML")]
    public class PMLController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpGet, Route("Alive/{DeviceID}")]
        public HttpResponseMessage Alive(int DeviceID)
        {
            try
            {
                PMLStatus.KeepAlive(DeviceID);
                return Request.CreateResponse(HttpStatusCode.OK, (int)DeviceID);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PML.Alive: " + e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
            }
        }

        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpGet, Route("PmlParent/{DeviceID}")]
        public HttpResponseMessage PmlParent(int DeviceID)
        {
            try
            {
                Device_BLL device_bll = new Device_BLL();
                int PmlDeviceID = device_bll.PmlParent(DeviceID);
                device_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, PmlDeviceID);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PML.Alive: " + e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
            }
        }
    }
}