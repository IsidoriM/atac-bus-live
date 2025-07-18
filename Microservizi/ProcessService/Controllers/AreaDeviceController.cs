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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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

            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}