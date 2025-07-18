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
    [RoutePrefix("AcsBadgeType")]
    public class AcsBadgeTypeController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeTypeGet/{AcsBadgeTypeID}/{AcsBadgeTypeName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsBadgeTypeGet(int AcsBadgeTypeID, string AcsBadgeTypeName, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsBadgeType> result;
                AcsBadgeType_BLL AcsBadgeType_bll = new AcsBadgeType_BLL();
                result = AcsBadgeType_bll.AcsBadgeTypeGet(AcsBadgeTypeID, DF.Str(AcsBadgeTypeName), PageNumber, PageSize);
                AcsBadgeType_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeTypeUpd")]
        public HttpResponseMessage AcsBadgeTypeUpd(AcsBadgeType Item)
        {
            try
            {
                int result;
                AcsBadgeType_BLL AcsBadgeType_bll = new AcsBadgeType_BLL();
                result = AcsBadgeType_bll.AcsBadgeTypeUpd(Item);
                AcsBadgeType_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeTypeDel/{AcsBadgeTypeID}")]
        public HttpResponseMessage AcsBadgeTypeDel(int AcsBadgeTypeID)
        {
            try
            {
                int result;
                AcsBadgeType_BLL AcsBadgeType_bll = new AcsBadgeType_BLL();
                result = AcsBadgeType_bll.AcsBadgeTypeDel(AcsBadgeTypeID);
                AcsBadgeType_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}
