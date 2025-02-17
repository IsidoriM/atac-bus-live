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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadgeClassification.AcsBadgeClassificationGet: " + e.Message, "AcsBadgeClassificationGet", "AcsBadgeClassification", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadgeClassification.AcsBadgeClassificationGet: " + e.Message, "AcsBadgeClassificationGet", "AcsBadgeClassification", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadgeClassification.AcsUserBadgeClassificationGet: " + e.Message, "AcsUserBadgeClassificationGet", "AcsBadgeClassification", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadgeClassification.AcsUserBadgeClassificationGet: " + e.Message, "AcsUserBadgeClassificationGet", "AcsBadgeClassification", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}