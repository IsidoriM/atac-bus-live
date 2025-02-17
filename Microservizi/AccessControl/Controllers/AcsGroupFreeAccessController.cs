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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsGroupFreeAccess.AcsGroupFreeAccessGet: " + e.Message, "AcsGroupFreeAccessGet", "AcsGroupFreeAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsGroupFreeAccess.AcsGroupFreeAccessGet: " + e.Message, "AcsGroupFreeAccessGet", "AcsGroupFreeAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsGroupFreeAccess.AcsGroupFreeAccessUpd: " + e.Message, "AcsGroupFreeAccessUpd", "AcsGroupFreeAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsGroupFreeAccess.AcsGroupFreeAccessUpd: " + e.Message, "AcsGroupFreeAccessUpd", "AcsGroupFreeAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsGroupFreeAccess.AcsGroupFreeAccessDel: " + e.Message, "AcsGroupFreeAccessDel", "AcsGroupFreeAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsGroupFreeAccess.AcsGroupFreeAccessDel: " + e.Message, "AcsGroupFreeAccessDel", "AcsGroupFreeAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
