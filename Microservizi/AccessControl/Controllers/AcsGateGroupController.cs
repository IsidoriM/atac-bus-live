using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsGateGroupFilter;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsGateGroup")]
    public class AcsGateGroupController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGateGroupGet/{AcsGateGroupID}/{AcsGateGroupName}/{AcsGateGroupLocationID}/{AcsGateGroupLocationName}/{PageNumber}/{PageSize}/{UserID}/{TenantID}")]
        public HttpResponseMessage AcsGateGroupGet(int AcsGateGroupID, string AcsGateGroupName, int AcsGateGroupLocationID, string AcsGateGroupLocationName, int PageNumber, int PageSize, int UserID, int TenantID)
        {
            try
            {
                List<AcsGateGroup> result;
                AcsGateGroup_BLL AcsGateGroup_bll = new AcsGateGroup_BLL();
                result = AcsGateGroup_bll.AcsGateGroupGet(UserID, TenantID, AcsGateGroupID, DF.Str(AcsGateGroupName), AcsGateGroupLocationID, DF.Str(AcsGateGroupLocationName), PageNumber, PageSize);
                AcsGateGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsGateGroup.AcsGateGroupGet: " + e.Message, "AcsGateGroupGet", "AcsGateGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsGateGroup.AcsGateGroupGet: " + e.Message, "AcsGateGroupGet", "AcsGateGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsGateGroupUpd")]
        public HttpResponseMessage AcsGateGroupUpd(acsGateGroup Item)
        {
            try
            {
                int result;
                AcsGateGroup_BLL AcsGateGroup_bll = new AcsGateGroup_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                   Item.item.AcsGateGroupID > 0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                   LoggerOperator.Entity.ACS_ZONE,
                   Item.UserID, Item.RoleID, Item.TenantID,
                   AcsGateGroup_bll);
                if (Item.item.AcsGateGroupID > 0) lo.SetOldValue(Item.item.AcsGateGroupID);
                #endregion
                result = AcsGateGroup_bll.AcsGateGroupUpd(Item.UserID, Item.TenantID, Item.item);
                #region RDD LoggerOperator
                lo.SetNewValue(result);
                lo.StoreLog();
                #endregion
                AcsGateGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsGateGroup.AcsGateGroupUpd: " + e.Message, "AcsGateGroupUpd", "AcsGateGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsGateGroup.AcsGateGroupUpd: " + e.Message, "AcsGateGroupUpd", "AcsGateGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost]
        [Route("AcsGateGroupFilterGet")]
        public HttpResponseMessage AcsGateGroupFilterGet(AcsGateGroupFilterRequest request)
        {
            AcsGateGroup_BLL acsGateGroup_bll = new AcsGateGroup_BLL();  

            try
            {
                if (request == null || request.Param == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida. Il corpo della richiesta o i parametri sono mancanti.");
                }

           
                int totalPages;
                int totalCount;

                List<AcsGateGroupFilterResultDTO> result = acsGateGroup_bll.AcsGateGroupFilterGet(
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsGateGroup.AcsGateGroupFilterGet: " + e.Message, "AcsGateGroupFilterGet", "AcsGateGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsGateGroup.AcsGateGroupFilterGet: " + e.Message, "AcsGateGroupFilterGet", "AcsGateGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (acsGateGroup_bll != null)
                    acsGateGroup_bll.CloseConnection(); 
                
            }
        }

        [HttpGet, Route("AcsGateGroupDel/{AcsGateGroupID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage AcsGateGroupDel(int AcsGateGroupID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                int result;
                AcsGateGroup_BLL AcsGateGroup_bll = new AcsGateGroup_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_ZONE,
                    UserID, RoleID, TenantID,
                    AcsGateGroup_bll); lo.SetOldValue(AcsGateGroupID);
                #endregion
                result = AcsGateGroup_bll.AcsGateGroupDel(TenantID, AcsGateGroupID);
                #region RDD LoggerOperator
                lo.StoreLog();
                #endregion
                AcsGateGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsGateGroup.AcsGateGroupDel: " + e.Message, "AcsGateGroupDel", "AcsGateGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsGateGroup.AcsGateGroupDel: " + e.Message, "AcsGateGroupDel", "AcsGateGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
