using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsGateGroupDevice")]
    public class AcsGateGroupDeviceController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGateGroupDeviceGet/{AcsGateGroupDeviceID}/{DeviceID}/{AcsGateGroupID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsGateGroupDeviceGet(int AcsGateGroupDeviceID, int DeviceID, int AcsGateGroupID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsGateGroupDevice> result;
                AcsGateGroupDevice_BLL AcsGateGroupDevice_bll = new AcsGateGroupDevice_BLL();
                result = AcsGateGroupDevice_bll.AcsGateGroupDeviceGet(AcsGateGroupDeviceID, DeviceID, AcsGateGroupID, PageNumber, PageSize);
                AcsGateGroupDevice_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AcsGateGroupDeviceUpd")]
        public HttpResponseMessage AcsGateGroupDeviceUpd(acsGateGroupDevice Item)
        {
            try
            {
                int result;
                AcsGateGroupDevice_BLL AcsGateGroupDevice_bll = new AcsGateGroupDevice_BLL();
                result = AcsGateGroupDevice_bll.AcsGateGroupDeviceUpd(Item.UserID, Item.item);
                AcsGateGroupDevice_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

        //}

        [HttpGet, Route("AcsGateGroupDeviceDel/{AcsGateGroupDeviceID}/{UserID}")]
        public HttpResponseMessage AcsGateGroupDeviceDel(int AcsGateGroupDeviceID, int UserID)
        {
            try
            {
                int result;
                AcsGateGroupDevice_BLL AcsGateGroupDevice_bll = new AcsGateGroupDevice_BLL();
                result = AcsGateGroupDevice_bll.AcsGateGroupDeviceDel(UserID, AcsGateGroupDeviceID);
                AcsGateGroupDevice_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}
