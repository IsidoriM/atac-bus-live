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
    [RoutePrefix("AcsTimeBadgeGroup")]
    public class AcsTimeBadgeGroupController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsTimeBadgeGroupGet/{AcsTimeBadgeGroupID}/{AcsAuthBadgeGroupID}/{AcsTimeID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsTimeBadgeGroupGet(int AcsTimeBadgeGroupID, int AcsAuthBadgeGroupID, int AcsTimeID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsTimeBadgeGroup> result;
                AcsTimeBadgeGroup_BLL AcsTimeBadgeGroup_bll = new AcsTimeBadgeGroup_BLL();
                result = AcsTimeBadgeGroup_bll.AcsTimeBadgeGroupGet(AcsTimeBadgeGroupID, AcsAuthBadgeGroupID, AcsTimeID, PageNumber, PageSize);
                AcsTimeBadgeGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AcsTimeBadgeGroupUpd")]
        public HttpResponseMessage AcsTimeBadgeGroupUpd(acsTimeBadgeGroup Item)
        {
            try
            {
                int result;
                AcsTimeBadgeGroup_BLL AcsTimeBadgeGroup_bll = new AcsTimeBadgeGroup_BLL();
                result = AcsTimeBadgeGroup_bll.AcsTimeBadgeGroupUpd(Item.UserID, Item.item);
                AcsTimeBadgeGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("AcsTimeBadgeGroupDel/{AcsTimeBadgeGroupID}/{TenantID}")]
        public HttpResponseMessage AcsTimeBadgeGroupDel(int AcsTimeBadgeGroupID, int TenantID)
        {
            try
            {
                int result;
                AcsTimeBadgeGroup_BLL AcsTimeBadgeGroup_bll = new AcsTimeBadgeGroup_BLL();
                result = AcsTimeBadgeGroup_bll.AcsTimeBadgeGroupDel(TenantID, AcsTimeBadgeGroupID);
                AcsTimeBadgeGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}
