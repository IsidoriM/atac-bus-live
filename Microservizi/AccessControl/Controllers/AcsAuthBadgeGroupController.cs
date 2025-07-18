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
    [RoutePrefix("AcsAuthBadgeGroup")]
    public class AcsAuthBadgeGroupController : ApiController
    {
        [HttpGet, Route("AcsAuthBadgeGroupGet/{AcsAuthBadgeGroupID}/{AcsBadgeID}/{AcsGateGroupID}/{PageNumber}/{PageSize}/{TenantID}")]
        public HttpResponseMessage AcsAuthBadgeGroupGet(int AcsAuthBadgeGroupID, int AcsBadgeID, int AcsGateGroupID, int PageNumber, int PageSize, int TenantID)
        {
            try
            {
                List<AcsAuthBadgeGroup> result;
                AcsAuthBadgeGroup_BLL AcsAuthBadgeGroup_bll = new AcsAuthBadgeGroup_BLL();
                result = AcsAuthBadgeGroup_bll.AcsAuthBadgeGroupGet(TenantID, AcsAuthBadgeGroupID, AcsBadgeID, AcsGateGroupID, PageNumber, PageSize);
                AcsAuthBadgeGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AcsAuthBadgeGroupUpd")]
        public HttpResponseMessage AcsAuthBadgeGroupUpd(acsAuthBadgeGroup Item)
        {
            try
            {
                int result;
                AcsAuthBadgeGroup_BLL AcsAuthBadgeGroup_bll = new AcsAuthBadgeGroup_BLL();
                result = AcsAuthBadgeGroup_bll.AcsAuthBadgeGroupUpd(Item.TenantID, Item.item);
                AcsAuthBadgeGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("AcsAuthBadgeGroupDel/{AcsAuthBadgeGroupID}/{TenantID}")]
        public HttpResponseMessage AcsAuthBadgeGroupDel(int AcsAuthBadgeGroupID, int TenantID)
        {
            try
            {
                int result;
                AcsAuthBadgeGroup_BLL AcsAuthBadgeGroup_bll = new AcsAuthBadgeGroup_BLL();
                result = AcsAuthBadgeGroup_bll.AcsAuthBadgeGroupDel(TenantID, AcsAuthBadgeGroupID);
                AcsAuthBadgeGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}
