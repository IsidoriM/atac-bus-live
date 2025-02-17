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
    [RoutePrefix("DeviceStatusIcon")]
    public class DeviceStatusIconController : ApiController
    {
        [HttpGet, Route("DeviceStatusIconGet/{DeviceStatusIconID}/{PageNumber}/{PageSize}/{DeviceTypeName}")]
        public HttpResponseMessage DeviceStatusIconGet(int DeviceStatusIconID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            try
            {
                List<DeviceStatusIcon> result;
                DeviceStatusIcon_BLL devicestatusicon_bll = new DeviceStatusIcon_BLL();
                result = devicestatusicon_bll.DeviceStatusIconGet(DeviceStatusIconID, PageNumber, PageSize, DF.Str(DeviceTypeName));
                devicestatusicon_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceStatusIcon.DeviceStatusIconGet: " + e.Message, "DeviceStatusIconGet", "DeviceStatusIcon", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceStatusIcon.DeviceStatusIconGet: " + e.Message, "DeviceStatusIconGet", "DeviceStatusIcon", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("DeviceStatusIconUpd")]
        public HttpResponseMessage DeviceStatusIconUpd(DeviceStatusIcon Item)
        {
            try
            {
                Int32 result;
                DeviceStatusIcon_BLL devicestatusicon_bll = new DeviceStatusIcon_BLL();
                result = devicestatusicon_bll.DeviceStatusIconUpd(Item);
                devicestatusicon_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceStatusIcon.DeviceStatusIconUpd: " + e.Message, "DeviceStatusIconUpd", "DeviceStatusIcon", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceStatusIcon.DeviceStatusIconUpd: " + e.Message, "DeviceStatusIconUpd", "DeviceStatusIcon", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("DeviceStatusIconDel/{DeviceStatusIconID}")]
        public HttpResponseMessage DeviceStatusIconDel(int DeviceStatusIconID)
        {
            try
            {
                Int32 result;
                DeviceStatusIcon_BLL devicestatusicon_bll = new DeviceStatusIcon_BLL();
                result = devicestatusicon_bll.DeviceStatusIconDel(DeviceStatusIconID);
                devicestatusicon_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL DeviceStatusIcon.DeviceStatusIconDel: " + e.Message, "DeviceStatusIconDel", "DeviceStatusIcon", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR DeviceStatusIcon.DeviceStatusIconDel: " + e.Message, "DeviceStatusIconDel", "DeviceStatusIcon", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}