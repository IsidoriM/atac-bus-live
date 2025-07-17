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

namespace Landscape.DeviceConfiguration.Controllers
{
    [RoutePrefix("DeviceBrand")]
    public class DeviceBrandController : ApiController
    {
        [HttpGet, Route("DeviceBrandGet/{DeviceBrandID}/{PageNumber}/{PageSize}/{DeviceBrandName}")]
        public HttpResponseMessage DeviceBrandGet(int DeviceBrandID, int PageNumber, int PageSize, String DeviceBrandName)
        {
            try
            {
                List<DeviceBrand> result;
                DeviceBrand_BLL devicebrand_bll = new DeviceBrand_BLL();
                result = devicebrand_bll.DeviceBrandGet(DeviceBrandID, PageNumber, PageSize, DF.Str(DeviceBrandName));
                devicebrand_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("DeviceBrandUpd")]
        public HttpResponseMessage DeviceBrandUpd(DeviceBrand Item)
        {
            try
            {
                Int32 result;
                DeviceBrand_BLL devicebrand_bll = new DeviceBrand_BLL();
                result = devicebrand_bll.DeviceBrandUpd(Item);
                devicebrand_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("DeviceBrandDel/{DeviceBrandID}")]
        public HttpResponseMessage DeviceBrandDel(int DeviceBrandID)
        {
            try
            {
                Int32 result;
                DeviceBrand_BLL devicebrand_bll = new DeviceBrand_BLL();
                result = devicebrand_bll.DeviceBrandDel(DeviceBrandID);
                devicebrand_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}