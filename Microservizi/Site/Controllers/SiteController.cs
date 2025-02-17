using System;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.LogController;

namespace Landscape.WebSite.Controllers
{
	[RoutePrefix("Site")]
	public class SiteController : ApiController
	{
        [HttpGet, Route("SiteGet/{SiteID}/{PageNumber}/{PageSize}/{SiteName}/{UserID}/{GlobalTenantID}")]
        public HttpResponseMessage SiteGet(int SiteID, int PageNumber, int PageSize, String SiteName, int UserID, int GlobalTenantID)
		{
			try
			{
				List<Site> result; 
				Site_BLL site_bll = new Site_BLL();
                int TenantID = GlobalTenantID == (int)Const.UserRoles.Admin ? -1 : GlobalTenantID;
                result = site_bll.SiteGet(UserID, TenantID, SiteID, PageNumber, PageSize, DF.Str(SiteName));

				site_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Site.SiteGet: " + e.Message, "SiteGet", "Site", "Landscape.Site", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteGet: " + e.Message, "SiteGet", "Site", "Landscape.Site", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("SiteUserGet/{UserID}")]
        public HttpResponseMessage SiteUserGet(int UserID)
		{
			try
			{
                List<Site> result;
				Site_BLL Site_bll = new Site_BLL();
                result = Site_bll.SiteUserGet(UserID);
				Site_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Site.SiteUserGet: " + e.Message, "SiteUserGet", "Site", "Landscape.Site", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteUserGet: " + e.Message, "SiteUserGet", "Site", "Landscape.Site", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("SiteInfoGet/{SiteID}/{UserID}/{TenantID}")]
        public HttpResponseMessage SiteInfoGet(int SiteID, int UserID, int TenantID)
        {
            try
            {
                List<SiteInfo> result;
                Site_BLL site_bll = new Site_BLL();
                result = site_bll.SiteInfoGet(UserID, TenantID, SiteID);
                site_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Site.SiteInfoGet: " + e.Message, "SiteInfoGet", "Site", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Site.SiteInfoGet: " + e.Message, "SiteInfoGet", "Site", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

		[HttpPost, Route("SiteUpd")]
		public HttpResponseMessage SiteUpd(site Item)
		{
			try
			{
				Int32 result;
				Site_BLL site_bll = new Site_BLL();
				#region RDD LoggerOperator
				LoggerOperator lo = new LoggerOperator(
				   Item.item.SiteID.HasValue ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
				   LoggerOperator.Entity.SITE,
				   Item.UserID, Item.RoleID, Item.TenantID,
				   site_bll);
				if (Item.item.SiteID.HasValue) lo.SetOldValue(Item.item.SiteID.Value);
				#endregion
				result = site_bll.SiteUpd(Item.item);
				#region RDD LoggerOperator
				lo.SetNewValue(result);
				lo.StoreLog();
				#endregion
				site_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Site.SiteUpd: " + e.Message, "SiteUpd", "Site", "Landscape.Site", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteUpd: " + e.Message, "SiteUpd", "Site", "Landscape.Site", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
		}

        [HttpPost, Route("SitePositionUpd")]
        public HttpResponseMessage SitePositionUpd(site Item)
        {
            try
            {
                Int32 result;
                Site_BLL site_bll = new Site_BLL();
				#region RDD LoggerOperator
				LoggerOperator lo = new LoggerOperator(
				   Item.item.SiteID.HasValue ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
				   LoggerOperator.Entity.SITE,
				   Item.UserID, Item.RoleID, Item.TenantID,
				   site_bll);
				if (Item.item.SiteID.HasValue) lo.SetOldValue(Item.item.SiteID.Value);
				#endregion
				result = site_bll.SitePositionUpd(Item.item);
				#region RDD LoggerOperator
				lo.SetNewValue(result);
				lo.StoreLog();
				#endregion
				site_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Site.SitePositionUpd: " + e.Message, "SitePositionUpd", "Site", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Site.SitePositionUpd: " + e.Message, "SitePositionUpd", "Site", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

		[HttpGet, Route("SiteDel/{SiteID}/{UserID}/{RoleID}/{TenantID}")]
		public HttpResponseMessage SiteDel(int SiteID, int UserID, int RoleID, int TenantID)
		{
			try
			{
				Int32 result;
				Site_BLL site_bll = new Site_BLL();
				#region RDD LoggerOperator
				LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
					LoggerOperator.Entity.SITE,
                    UserID, RoleID, TenantID,
					site_bll); lo.SetOldValue(SiteID);
				#endregion
				result = site_bll.SiteDel(SiteID);
				#region RDD LoggerOperator
				lo.StoreLog();
				#endregion
				site_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Site.SiteDel: " + e.Message, "SiteDel", "Site", "Landscape.Site", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteDel: " + e.Message, "SiteDel", "Site", "Landscape.Site", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("SiteTenantGet/{SiteID}")]
        public HttpResponseMessage SiteTenantGet(int SiteID)
        {
            try
            {
                List<SiteTenant> result;
                Site_BLL location_bll = new Site_BLL();
                result = location_bll.SiteTenantGet(SiteID);
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Site.SiteTenantGet: " + e.Message, "SiteTenantGet", "Site", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Site.SiteTenantGet: " + e.Message, "SiteTenantGet", "Site", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}