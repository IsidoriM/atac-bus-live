using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.WebSite;
using Landscape.LogController;

namespace Landscape.TenantAPI.Controllers
{
    [RoutePrefix("Tenant")]
    public class TenantController : ApiController
    {
        [HttpGet, Route("TenantGet/{TenantID}/{TenantName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage TenantGet(int TenantID, string TenantName, int PageNumber, int PageSize)
        {
            try
            {
                List<Tenant> result;
                Tenant_BLL auth_bll = new Tenant_BLL();
                result = auth_bll.TenantGet(0, TenantID, DF.Str(TenantName), PageNumber, PageSize);
                auth_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Tenant.TenantGet: " + e.Message, "TenantGet", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Tenant.TenantGet: " + e.Message, "TenantGet", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TenantUserGet/{UserID}")]
        public HttpResponseMessage TenantUserGet(int UserID)
        {
            try
            {
                List<Tenant> result;
                Tenant_BLL auth_bll = new Tenant_BLL();
                result = auth_bll.TenantGet(UserID, 0, null, 0, 0);
                auth_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Tenant.TenantUserGet: " + e.Message, "TenantUserGet", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Tenant.TenantUserGet: " + e.Message, "TenantUserGet", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("TenantImgGet/{TenantID}")]
        public HttpResponseMessage TenantImgGet(int TenantID)
        {
            try
            {
                List<Tenant> result;
                Tenant_BLL tenant_bll = new Tenant_BLL();
                result = tenant_bll.TenantImgGet(TenantID);

                tenant_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Tenant.TenantImgGet: " + e.Message, "TenantImgGet", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Tenant.TenantImgGet: " + e.Message, "TenantImgGet", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TenantThumbGet/{TenantID}")]
        public HttpResponseMessage TenantThumbGet(int TenantID)
        {
            try
            {
                List<Tenant> result;
                Tenant_BLL tenant_bll = new Tenant_BLL();
                result = tenant_bll.TenantThumbGet(TenantID);

                tenant_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Tenant.TenantThumbGet: " + e.Message, "TenantThumbGet", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Tenant.TenantThumbGet: " + e.Message, "TenantThumbGet", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("TenantUpd")]
        public HttpResponseMessage TenantUpd(tenant Item)
        {
            try
            {
                Int32 result;
                Tenant_BLL tenant_bll = new Tenant_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                    Item.item.TenantID.HasValue ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                    LoggerOperator.Entity.TENANT,
                    Item.UserID, Item.RoleID, Item.TenantID,
                    tenant_bll);
                if (Item.item.TenantID.HasValue) lo.SetOldValue(Item.item.TenantID.Value);
                #endregion
                result = tenant_bll.TenantUpd(Item.item);
                #region RDD LoggerOperator
                lo.SetNewValue(result);
                lo.StoreLog();
                #endregion
                tenant_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TenantUpd.SiteUpd: " + e.Message, "TenantUpd", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TenantUpd.SiteUpd: " + e.Message, "TenantUpd", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TenantDel/{TenantID}/{UserID}/{RoleID}/{GlobalTenantID}")]
        public HttpResponseMessage TenantDel(int TenantID, int UserID, int RoleID, int GlobalTenantID)
        {
            try
            {
                Int32 result;
                Tenant_BLL tenant_bll = new Tenant_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.TENANT,
                    UserID, RoleID, GlobalTenantID,
                    tenant_bll); lo.SetOldValue(TenantID);
                #endregion
                result = tenant_bll.TenantDel(TenantID);
                #region RDD LoggerOperator
                lo.StoreLog();
                #endregion
                tenant_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Tenant.TenantDel: " + e.Message, "TenantDel", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Tenant.TenantDel: " + e.Message, "TenantDel", "Tenant", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

    }
}