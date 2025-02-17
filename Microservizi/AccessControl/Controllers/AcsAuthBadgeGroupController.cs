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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAuthBadgeGroup.AcsAuthBadgeGroupGet: " + e.Message, "AcsAuthBadgeGroupGet", "AcsAuthBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAuthBadgeGroup.AcsAuthBadgeGroupGet: " + e.Message,"AcsAuthBadgeGroupGet", "AcsAuthBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAuthBadgeGroup.AcsAuthBadgeGroupUpd: " + e.Message, "AcsAuthBadgeGroupUpd", "AcsAuthBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAuthBadgeGroup.AcsAuthBadgeGroupUpd: " + e.Message, "AcsAuthBadgeGroupUpd", "AcsAuthBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAuthBadgeGroup.AcsAuthBadgeGroupDel: " + e.Message, "AcsAuthBadgeGroupDel", "AcsAuthBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAuthBadgeGroup.AcsAuthBadgeGroupDel: " + e.Message, "AcsAuthBadgeGroupDel", "AcsAuthBadgeGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
