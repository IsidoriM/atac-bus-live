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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceType.DeviceTypeGet: " + e.Message, "DeviceTypeGet", "DeviceType", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceType.DeviceTypeGet: " + e.Message, "DeviceTypeGet", "DeviceType", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceType.StatValueDeviceTypeGet: " + e.Message, "StatValueDeviceTypeGet", "DeviceType", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceType.StatValueDeviceTypeGet: " + e.Message, "StatValueDeviceTypeGet", "DeviceType", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceType.DeviceTypeUpd: " + e.Message, "DeviceTypeUpd", "DeviceType", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceType.DeviceTypeUpd: " + e.Message, "DeviceTypeUpd", "DeviceType", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceType.DeviceTypeDel: " + e.Message, "DeviceTypeDel", "DeviceType", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceType.DeviceTypeDel: " + e.Message, "DeviceTypeDel", "DeviceType", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}