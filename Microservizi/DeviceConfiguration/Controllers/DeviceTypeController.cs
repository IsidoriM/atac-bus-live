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
    [RoutePrefix("DeviceType")]
    public class DeviceTypeController : ApiController
    {
        [HttpGet, Route("DeviceTypeGet/{DeviceTypeID}/{PageNumber}/{PageSize}/{DeviceTypeName}")]
        public HttpResponseMessage DeviceTypeGet(int DeviceTypeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            try
            {
                List<DeviceType> result;
                DeviceType_BLL devicetype_bll = new DeviceType_BLL();
                result = devicetype_bll.DeviceTypeGet(DeviceTypeID, PageNumber, PageSize, DF.Str(DeviceTypeName));
                devicetype_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("StatValueDeviceTypeGet")]
        public HttpResponseMessage StatValueDeviceTypeGet()
        {
            try
            {
                List<DeviceType> result;
                DeviceType_BLL devicetype_bll = new DeviceType_BLL();
                result = devicetype_bll.StatValueDeviceTypeGet();
                devicetype_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("DeviceTypeUpd")]
        public HttpResponseMessage DeviceTypeUpd(DeviceType Item)
        {
            try
            {
                Int32 result;
                DeviceType_BLL devicetype_bll = new DeviceType_BLL();
                result = devicetype_bll.DeviceTypeUpd(Item);
                devicetype_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("DeviceTypeDel/{DeviceTypeID}")]
        public HttpResponseMessage DeviceTypeDel(int DeviceTypeID)
        {
            try
            {
                Int32 result;
                DeviceType_BLL devicetype_bll = new DeviceType_BLL();
                result = devicetype_bll.DeviceTypeDel(DeviceTypeID);
                devicetype_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}