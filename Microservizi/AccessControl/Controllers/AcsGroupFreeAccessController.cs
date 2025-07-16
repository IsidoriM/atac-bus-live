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
    [RoutePrefix("AcsGroupFreeAccess")]
    public class AcsGroupFreeAccessController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGroupFreeAccessGet/{AcsGroupFreeAccessID}/{AcsGateGroupID}/{AcsTimeID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsGroupFreeAccessGet(int AcsGroupFreeAccessID, int AcsGateGroupID, int AcsTimeID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsGroupFreeAccess> result;
                AcsGroupFreeAccess_BLL AcsGroupFreeAccess_bll = new AcsGroupFreeAccess_BLL();
                result = AcsGroupFreeAccess_bll.AcsGroupFreeAccessGet(AcsGroupFreeAccessID, AcsGateGroupID, AcsTimeID, PageNumber, PageSize);
                AcsGroupFreeAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AcsGroupFreeAccessUpd")]
        public HttpResponseMessage AcsGroupFreeAccessUpd(acsGroupFreeAccess Item)
        {
            try
            {
                int result;
                AcsGroupFreeAccess_BLL AcsGroupFreeAccess_bll = new AcsGroupFreeAccess_BLL();
                result = AcsGroupFreeAccess_bll.AcsGroupFreeAccessUpd(Item.TenantID, Item.item);
                AcsGroupFreeAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("AcsGroupFreeAccessDel/{AcsGroupFreeAccessID}/{TenantID}")]
        public HttpResponseMessage AcsGroupFreeAccessDel(int AcsGroupFreeAccessID, int TenantID)
        {
            try
            {
                int result;
                AcsGroupFreeAccess_BLL AcsGroupFreeAccess_bll = new AcsGroupFreeAccess_BLL();
                result = AcsGroupFreeAccess_bll.AcsGroupFreeAccessDel(TenantID, AcsGroupFreeAccessID);
                AcsGroupFreeAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}
