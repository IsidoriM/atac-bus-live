using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsBadgeClassification")]
    public class AcsBadgeClassificationController : ApiController
    {
        [HttpGet, Route("AcsBadgeClassificationGet/{AcsBadgeClassificationID}/{AcsBadgeClassificationName}/{PageNumber}/{PageSize}/{UserID}")]
        public HttpResponseMessage AcsBadgeClassificationGet(int AcsBadgeClassificationID, string AcsBadgeClassificationName, int PageNumber, int PageSize, int UserID)
        {
            try
            {
                List<AcsBadgeClassification> result;
                AcsBadgeClassification_BLL AcsBadgeClassification_bll = new AcsBadgeClassification_BLL();
                result = AcsBadgeClassification_bll.AcsBadgeClassificationGet(UserID, AcsBadgeClassificationID, DF.Str(AcsBadgeClassificationName), PageNumber, PageSize);
                AcsBadgeClassification_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("AcsUserBadgeClassificationGet/{UserID}")]
        public HttpResponseMessage AcsUserBadgeClassificationGet(int UserID)
        {
            try
            {
                List<AcsBadgeClassification> result;
                AcsBadgeClassification_BLL AcsBadgeClassification_bll = new AcsBadgeClassification_BLL();
                result = AcsBadgeClassification_bll.AcsUserBadgeClassificationGet(UserID);
                AcsBadgeClassification_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}