using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsUserBadge")]
    public class AcsUserBadgeController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsUserBadgeGet/{AcsUserBadgeID}/{AcsUserID}/{AcsBadgeID}/{AcsUserBadgeDateStart}" +
            "/{AcsUserBadgeDateEnd}/{AcsUserBadgeActive}/{AcsUserBadgeOffline}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserBadgeGet(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserBadgeDateStart,
            string AcsUserBadgeDateEnd, bool? AcsUserBadgeActive, bool? AcsUserBadgeOffline, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsUserBadge> result;
                AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                result = AcsUserBadge_bll.AcsUserBadgeGet(AcsUserBadgeID, AcsUserID, AcsBadgeID, DF.Str(AcsUserBadgeDateStart),
                    DF.Str(AcsUserBadgeDateEnd), AcsUserBadgeActive, AcsUserBadgeOffline, PageNumber, PageSize);
                AcsUserBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUserBadge.AcsUserBadgeGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUserBadge.AcsUserBadgeGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsUserBadgeAssignmentGet/{AcsUserBadgeID}/{AcsUserID}/{AcsBadgeID}/{AcsUserName}/{AcsUserLastName}/{AcsUserFiscalCode}/" +
            "{AcsUserTenantID}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTenantID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserBadgeAssignmentGet(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserName,
            string AcsUserLastName, string AcsUserFiscalCode,int AcsUserTenantID, string AcsBadgeCode, string AcsBadgeCode2, string AcsBadgeSN, int AcsBadgeTenantID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsUserBadgeAssignment> result;
                AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                result = AcsUserBadge_bll.AcsUserBadgeAssignmentGet(AcsUserBadgeID, AcsUserID, AcsBadgeID, DF.Str(AcsUserName),
                    DF.Str(AcsUserLastName), DF.Str(AcsUserFiscalCode), AcsUserTenantID, DF.Str(AcsBadgeCode), DF.Str(AcsBadgeSN), DF.Str(AcsBadgeCode2), AcsBadgeTenantID,  PageNumber, PageSize);
                AcsUserBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUserBadge.AcsUserBadgeGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUserBadge.AcsUserBadgeGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsUserBadgeUpd")]
        public HttpResponseMessage AcsUserBadgeUpd(acsUserBadge Item)
        {
            try
            {
                int result;
                AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                result = AcsUserBadge_bll.AcsUserBadgeUpd(Item.TenantID, Item.item);
                AcsUserBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUserBadge.AcsUserBadgeUpd: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUserBadge.AcsUserBadgeUpd: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsUserBadgeDel/{AcsUserBadgeID}")]
        public HttpResponseMessage AcsUserBadgeDel(int AcsUserBadgeID)
        {
            try
            {
                int result;
                AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                result = AcsUserBadge_bll.AcsUserBadgeDel(AcsUserBadgeID);
                AcsUserBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUserBadge.AcsUserBadgeDel: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUserBadge.AcsUserBadgeDel: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
