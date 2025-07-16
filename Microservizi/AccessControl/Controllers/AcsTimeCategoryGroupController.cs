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
    [RoutePrefix("AcsTimeCategoryGroup")]
    public class AcsTimeCategoryGroupController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsTimeCategoryGroupGet/{AcsTimeCategoryGroupID}/{AcsAuhtCategoryGroupID}/{AcsTimeID}/{AcsGateGroupID}/{AcsCategoryID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsTimeCategoryGroupGet(int AcsTimeCategoryGroupID, int AcsAuhtCategoryGroupID, int AcsTimeID, int AcsGateGroupID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsTimeCategoryGroup> result;
                AcsTimeCategoryGroup_BLL AcsTimeCategoryGroup_bll = new AcsTimeCategoryGroup_BLL();
                result = AcsTimeCategoryGroup_bll.AcsTimeCategoryGroupGet(AcsTimeCategoryGroupID, AcsAuhtCategoryGroupID, AcsTimeID, AcsGateGroupID, AcsCategoryID, PageNumber, PageSize);
                AcsTimeCategoryGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsTimeCategoryGroupUpd")]
        public HttpResponseMessage AcsTimeCategoryGroupUpd(AcsTimeCategoryGroup Item)
        {
            try
            {
                int result;
                AcsTimeCategoryGroup_BLL AcsTimeCategoryGroup_bll = new AcsTimeCategoryGroup_BLL();
                result = AcsTimeCategoryGroup_bll.AcsTimeCategoryGroupUpd(Item);
                AcsTimeCategoryGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsTimeCategoryGroupDel/{AcsTimeCategoryGroupID}")]
        public HttpResponseMessage AcsTimeCategoryGroupDel(int AcsTimeCategoryGroupID)
        {
            try
            {
                int result;
                AcsTimeCategoryGroup_BLL AcsTimeCategoryGroup_bll = new AcsTimeCategoryGroup_BLL();
                result = AcsTimeCategoryGroup_bll.AcsTimeCategoryGroupDel(AcsTimeCategoryGroupID);
                AcsTimeCategoryGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}
