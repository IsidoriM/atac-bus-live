using System;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("AreaDevice")]
    public class AreaDeviceController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AreaDeviceGet/{AreaDeviceID}/{PageNumber}/{PageSize}/{AreaName}/{DeviceName}")]
        public HttpResponseMessage AreaDeviceGet(int AreaDeviceID, int PageNumber, int PageSize, String AreaName, String DeviceName)
        {
            try
            {
                List<AreaDevice> result;
                AreaDevice_BLL AreaDevice_bll = new AreaDevice_BLL();

                result = AreaDevice_bll.AreaDeviceGet(AreaDeviceID, PageNumber, PageSize, DF.Str(AreaName), DF.Str(DeviceName));
                AreaDevice_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AreaDevice.AreaDeviceGet: " + e.Message, "AreaDeviceGet", "AreaDevice", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AreaDevice.AreaDeviceGet: " + e.Message, "AreaDeviceGet", "AreaDevice", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AreaDeviceUpd")]
        public HttpResponseMessage AreaDeviceUpd(AreaDevice Item)
        {
            try
            {
                Int32 result;
                AreaDevice_BLL AreaDevice_bll = new AreaDevice_BLL();
                result = AreaDevice_bll.AreaDeviceUpd(Item);
                AreaDevice_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AreaDevice.AreaDeviceUpd: " + e.Message, "AreaDeviceUpd", "AreaDevice", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AreaDevice.AreaDeviceUpd: " + e.Message, "AreaDeviceUpd", "AreaDevice", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AreaDeviceDel/{AreaDeviceID}")]
        public HttpResponseMessage AreaDeviceDel(int AreaDeviceID)
        {
            try
            {
                Int32 result;
                AreaDevice_BLL AreaDevice_bll = new AreaDevice_BLL();
                result = AreaDevice_bll.AreaDeviceDel(AreaDeviceID);
                AreaDevice_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AreaDevice.AreaDeviceDel: " + e.Message, "AreaDeviceDel", "AreaDevice", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AreaDevice.AreaDeviceDel: " + e.Message, "AreaDeviceDel", "AreaDevice", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}