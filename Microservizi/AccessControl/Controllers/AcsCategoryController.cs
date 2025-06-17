using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.CategoryFilter;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsCategory")]
    public class AcsCategoryController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCategoryGet/{AcsCategoryID}/{AcsCategoryName}/{AcsCategoryDateStart}/{AcsCategoryDateEnd}/{AcsCategoryFreeAccess}/{PageNumber}/{PageSize}/{UserID}/{TenantID}")]
        public HttpResponseMessage AcsCategoryGet(int AcsCategoryID, string AcsCategoryName, string AcsCategoryDateStart, string AcsCategoryDateEnd, string AcsCategoryFreeAccess, int PageNumber, int PageSize, int UserID, int TenantID)
        {
            try
            {
                List<AcsCategory> result;
                AcsCategory_BLL AcsCategory_bll = new AcsCategory_BLL();

                result = AcsCategory_bll.AcsCategoryGet(UserID, TenantID, AcsCategoryID, DF.Str(AcsCategoryName), DF.Dt(AcsCategoryDateStart), DF.Dt(AcsCategoryDateEnd),DF.Bl(AcsCategoryFreeAccess), PageNumber, PageSize);
                AcsCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsCategory.AcsCategoryGet: " + e.Message, "AcsCategoryGet", "AcsCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCategory.AcsCategoryGet: " + e.Message, "AcsCategoryGet", "AcsCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsCategoryUpd")]
        public HttpResponseMessage AcsCategoryUpd(acsCategory Item)
        {
            try
            {
                int result;
                AcsCategory_BLL AcsCategory_bll = new AcsCategory_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                   Item.item.AcsCategoryID > 0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                   LoggerOperator.Entity.ACS_CATEGORY,
                   Item.UserID, Item.RoleID, Item.TenantID,
                   AcsCategory_bll);
                if (Item.item.AcsCategoryID > 0) lo.SetOldValue(Item.item.AcsCategoryID);
                #endregion
                result = AcsCategory_bll.AcsCategoryUpd(Item.UserID, Item.TenantID, Item.item);
                #region RDD LoggerOperator
                lo.SetNewValue(result);
                lo.StoreLog();
                #endregion
                AcsCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsCategory.AcsCategoryUpd: " + e.Message, "AcsCategoryUpd", "AcsCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCategory.AcsCategoryUpd: " + e.Message, "AcsCategoryUpd", "AcsCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCategoryDel/{AcsCategoryID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage AcsCategoryDel(int AcsCategoryID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                int result;
                AcsCategory_BLL AcsCategory_bll = new AcsCategory_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_CATEGORY,
                    UserID, RoleID, TenantID,
                    AcsCategory_bll); lo.SetOldValue(AcsCategoryID);
                #endregion
                result = AcsCategory_bll.AcsCategoryDel(AcsCategoryID);
                #region RDD LoggerOperator
                lo.StoreLog();
                #endregion
                AcsCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsCategory.AcsCategoryDel: " + e.Message, "AcsCategoryDel", "AcsCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCategory.AcsCategoryDel: " + e.Message, "AcsCategoryDel", "AcsCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsCategoryFilterGet")]
        public HttpResponseMessage AcsCategoryFilterGet(AcsCategoryFilterRequest request)
        {
            AcsCategory_BLL AcsCategory_bll = new AcsCategory_BLL();
            
            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                int totalPages;
                int totalCount;

                List<AcsCategoryFilterResultDTO> result = AcsCategory_bll.AcsCategoryFilterGet(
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
                Log.WriteError("ERROR SQL AcsCategory.AcsCategoryFilterGet: " + e.Message, "AcsCategoryFilterGet", "AcsCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCategory.AcsCategoryFilterGet: " + e.Message, "AcsCategoryFilterGet", "AcsCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (AcsCategory_bll != null)
                    AcsCategory_bll.CloseConnection();
            }
        }


    }
}
