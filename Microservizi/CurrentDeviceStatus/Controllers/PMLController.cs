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
    [RoutePrefix("PML")]
    public class PMLController : ApiController
    {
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
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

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
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}