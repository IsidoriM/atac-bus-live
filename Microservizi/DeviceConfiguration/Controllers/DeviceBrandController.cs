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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceBrand.DeviceBrandGet: " + e.Message, "DeviceBrandGet", "DeviceBrand", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceBrand.DeviceBrandGet: " + e.Message, "DeviceBrandGet", "DeviceBrand", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceBrand.DeviceBrandUpd: " + e.Message, "DeviceBrandUpd", "DeviceBrand", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceBrand.DeviceBrandUpd: " + e.Message, "DeviceBrandUpd", "DeviceBrand", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceBrand.DeviceBrandDel: " + e.Message, "DeviceBrandDel", "DeviceBrand", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceBrand.DeviceBrandDel: " + e.Message, "DeviceBrandDel", "DeviceBrand", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}