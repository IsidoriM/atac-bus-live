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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsTimeBadgeGroup.AcsTimeBadgeGroupGet: " + e.Message, "AcsTimeBadgeGroupGet", "AcsTimeBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsTimeBadgeGroup.AcsTimeBadgeGroupGet: " + e.Message, "AcsTimeBadgeGroupGet", "AcsTimeBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsTimeBadgeGroupUpd")]
        public HttpResponseMessage AcsTimeBadgeGroupUpd(acsTimeBadgeGroup Item)
        {
            try
            {
                int result;
                AcsTimeBadgeGroup_BLL AcsTimeBadgeGroup_bll = new AcsTimeBadgeGroup_BLL();
                result = AcsTimeBadgeGroup_bll.AcsTimeBadgeGroupUpd(Item.TenantID, Item.item);
                AcsTimeBadgeGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsTimeBadgeGroup.AcsTimeBadgeGroupUpd: " + e.Message, "AcsTimeBadgeGroupUpd", "AcsTimeBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsTimeBadgeGroup.AcsTimeBadgeGroupUpd: " + e.Message, "AcsTimeBadgeGroupUpd", "AcsTimeBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsTimeBadgeGroup.AcsTimeBadgeGroupDel: " + e.Message, "AcsTimeBadgeGroupDel", "AcsTimeBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsTimeBadgeGroup.AcsTimeBadgeGroupDel: " + e.Message, "AcsTimeBadgeGroupDel", "AcsTimeBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
