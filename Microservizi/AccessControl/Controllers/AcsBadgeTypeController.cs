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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadgeType.AcsBadgeTypeGet: " + e.Message, "AcsBadgeTypeGet", "AcsBadgeType", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadgeType.AcsBadgeTypeGet: " + e.Message, "AcsBadgeTypeGet", "AcsBadgeType", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadgeType.AcsBadgeTypeUpd: " + e.Message, "AcsBadgeTypeUpd", "AcsBadgeType", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadgeType.AcsBadgeTypeUpd: " + e.Message, "AcsBadgeTypeUpd", "AcsBadgeType", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadgeType.AcsBadgeTypeDel: " + e.Message, "AcsBadgeTypeDel", "AcsBadgeType", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadgeType.AcsBadgeTypeDel: " + e.Message, "AcsBadgeTypeDel", "AcsBadgeType", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
