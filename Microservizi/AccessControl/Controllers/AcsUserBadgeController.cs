using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsBadgeFilter;
using Landscape.LogController;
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
        [HttpGet, Route("AcsUserBadgeGet/{AcsUserBadgeID}/{AcsUserID}/{AcsBadgeID}/{AcsUserBadgeDateStart}" +
            "/{AcsUserBadgeDateEnd}/{AcsUserBadgeActive}/{AcsUserBadgeOffline}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserBadgeGet(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserBadgeDateStart,
            string AcsUserBadgeDateEnd, string AcsUserBadgeActive, string AcsUserBadgeOffline, int PageNumber, int PageSize)
        {
            bool? BadgeActive = null;
            if ( AcsUserBadgeActive != "null") BadgeActive = Convert.ToBoolean(AcsUserBadgeActive);
            bool? BadgeOffline = null;
            if (AcsUserBadgeOffline != "null") BadgeOffline = Convert.ToBoolean(AcsUserBadgeActive);

            try
            {
                List<AcsUserBadge> result;
                AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                result = AcsUserBadge_bll.AcsUserBadgeGet(AcsUserBadgeID, AcsUserID, AcsBadgeID, DF.Str(AcsUserBadgeDateStart),
                    DF.Str(AcsUserBadgeDateEnd), BadgeActive, BadgeOffline, PageNumber, PageSize);
                AcsUserBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("AcsUserBadgeAssignmentGet/{AcsUserBadgeID}/{AcsUserID}/{AcsBadgeID}/{AcsUserName}/{AcsUserLastName}/{AcsUserFiscalCode}/" +
            "{AcsUserTenantID}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTenantID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserBadgeAssignmentGet(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserName,
            string AcsUserLastName, string AcsUserFiscalCode, int AcsUserTenantID, string AcsBadgeCode, string AcsBadgeCode2, string AcsBadgeSN, int AcsBadgeTenantID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsUserBadgeAssignment> result;
                AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                result = AcsUserBadge_bll.AcsUserBadgeAssignmentGet(AcsUserBadgeID, AcsUserID, AcsBadgeID, DF.Str(AcsUserName),
                    DF.Str(AcsUserLastName), DF.Str(AcsUserFiscalCode), AcsUserTenantID, DF.Str(AcsBadgeCode), DF.Str(AcsBadgeSN), DF.Str(AcsBadgeCode2), AcsBadgeTenantID, PageNumber, PageSize);
                AcsUserBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("AcsUserBadgeUpd")]
        public HttpResponseMessage AcsUserBadgeUpd(acsUserBadge Item)
        {
            try
            {
                int result;
                AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                result = AcsUserBadge_bll.AcsUserBadgeUpd(Item.UserID, Item.item);
                AcsUserBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("AcsUserBadgeFilterGet")]
        public HttpResponseMessage AcsUserBadgeFilterGet(AcsUserBadgeFilterRequest request)
        {
            AcsUserBadge_BLL userBadge_bll = new AcsUserBadge_BLL();

            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                int totalPages;
                int totalCount;

                List<AcsUserBadgeFilterResultDTO> result = userBadge_bll.AcsUserBadgeFilterGet(
                    request.UserID,
                    request.Param,
                    out totalPages,
                    out totalCount
                );

                var response = new
                {
                    List = result,
                    _TotalPages = totalPages,
                    _TotalCount = totalCount
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
            finally
            {
                if (userBadge_bll != null)
                    userBadge_bll.CloseConnection();
            }
        }



    }
}
