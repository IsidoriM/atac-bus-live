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
    [RoutePrefix("DeviceModel")]
    public class DeviceModelController : ApiController
    {
        [HttpGet, Route("DeviceModelGet/{DeviceModelID}/{PageNumber}/{PageSize}/{DeviceModelName}")]
        public HttpResponseMessage DeviceModelGet(int DeviceModelID, int PageNumber, int PageSize, String DeviceModelName)
        {
            try
            {
                List<DeviceModel> result;
                DeviceModel_BLL devicemodel_bll = new DeviceModel_BLL();
                result = devicemodel_bll.DeviceModelGet(DeviceModelID, PageNumber, PageSize, DF.Str(DeviceModelName));
                devicemodel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceModel.DeviceModelGet: " + e.Message, "DeviceModelGet", "DeviceModel", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceModel.DeviceModelGet: " + e.Message, "DeviceModelGet", "DeviceModel", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("StatValueDeviceModelGet")]
        public HttpResponseMessage StatValueDeviceModelGet()
        {
            try
            {
                List<DeviceModel> result;
                DeviceModel_BLL devicemodel_bll = new DeviceModel_BLL();
                result = devicemodel_bll.StatValueDeviceModelGet();
                devicemodel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceModel.StatValueDeviceModelGet: " + e.Message, "StatValueDeviceModelGet", "DeviceModel", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceModel.StatValueDeviceModelGet: " + e.Message, "StatValueDeviceModelGet", "DeviceModel", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("DeviceModelUpd")]
        public HttpResponseMessage DeviceModelUpd(DeviceModel Item)
        {
            try
            {
                Int32 result;
                DeviceModel_BLL devicemodel_bll = new DeviceModel_BLL();
                result = devicemodel_bll.DeviceModelUpd(Item);
                devicemodel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceModel.DeviceModelUpd: " + e.Message, "DeviceModelUpd", "DeviceModel", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceModel.DeviceModelUpd: " + e.Message, "DeviceModelUpd", "DeviceModel", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("DeviceModelDel/{DeviceModelID}")]
        public HttpResponseMessage DeviceModelDel(int DeviceModelID)
        {
            try
            {
                Int32 result;
                DeviceModel_BLL devicemodel_bll = new DeviceModel_BLL();
                result = devicemodel_bll.DeviceModelDel(DeviceModelID);
                devicemodel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceModel.DeviceModelDel: " + e.Message, "DeviceModelDel", "DeviceModel", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceModel.DeviceModelDel: " + e.Message, "DeviceModelDel", "DeviceModel", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}