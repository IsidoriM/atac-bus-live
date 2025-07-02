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
using Landscape.LogController;
using CallingClasses;
using Landscape.DB.DML.SiteFilter;

namespace Landscape.WebSite.Controllers
{
	[RoutePrefix("Site")]
	public class SiteController : ApiController
	{
		[HttpGet, Route("SiteGet/{SiteID}/{SiteName}/{ProvinceName}/{RegionName}/{OrderBy}/{PageNumber}/{PageSize}/{UserID}/{RoleID}")]
		public HttpResponseMessage SiteGet(int SiteID, String SiteName, string ProvinceName, string RegionName, string OrderBy, int PageNumber, int PageSize, int UserID, int RoleID)
		{
			try
			{
				List<Site> result;
				Site_BLL site_bll = new Site_BLL();
				result = site_bll.SiteGet(UserID, SiteID, DF.Str(SiteName), DF.Str(ProvinceName), DF.Str(RegionName), DF.Str(OrderBy), PageNumber, PageSize);

				site_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Site.SiteGet: " + e.Message, "SiteGet", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteGet: " + e.Message, "SiteGet", "Site", "Landscape.WebSite", e);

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
				Log.WriteError("ERROR SQL Site.SiteUserGet: " + e.Message, "SiteUserGet", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteUserGet: " + e.Message, "SiteUserGet", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("SiteSubtypeGet")]
        public HttpResponseMessage SiteSubtypeGet()
        {
            try
            {
                List<SiteSubtype> result;
                Site_BLL Site_bll = new Site_BLL();
                result = Site_bll.SiteSubtypeGet();
                Site_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Site.SiteSubtypeGet: " + e.Message, "SiteSubtypeGet", "Site", "Landscape.WebSite", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Site.SiteSubtypeGet: " + e.Message, "SiteSubtypeGet", "Site", "Landscape.WebSite", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("SiteTypeGet")]
        public HttpResponseMessage SiteTypeGet()
        {
            try
            {
                List<SiteType> result;
                Site_BLL Site_bll = new Site_BLL();
                result = Site_bll.SiteTypeGet();
                Site_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Site.SiteTypeGet: " + e.Message, "SiteTypeGet", "Site", "Landscape.WebSite", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Site.SiteTypeGet: " + e.Message, "SiteTypeGet", "Site", "Landscape.WebSite", e);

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
				Log.WriteError("ERROR SQL Site.SiteInfoGet: " + e.Message, "SiteInfoGet", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteInfoGet: " + e.Message, "SiteInfoGet", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("RegionGet")]
        public HttpResponseMessage RegionGet()
        {
            try
            {
                List<Region> result;
                Site_BLL site_bll = new Site_BLL();
                result = site_bll.RegionGet();
                site_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Site.RegionGet: " + e.Message, "RegionGet", "Site", "Landscape.WebSite", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Site.RegionGet: " + e.Message, "RegionGet", "Site", "Landscape.WebSite", e);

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
				result = site_bll.SiteUpd(Item.UserID, Item.item);
				#region RDD LoggerOperator
				lo.SetNewValue(result);
				lo.StoreLog();
				#endregion
				site_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Site.SiteUpd: " + e.Message, "SiteUpd", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteUpd: " + e.Message, "SiteUpd", "Site", "Landscape.WebSite", e);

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
				   Item.UserID, Item.RoleID, -1,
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
				Log.WriteError("ERROR SQL Site.SitePositionUpd: " + e.Message, "SitePositionUpd", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SitePositionUpd: " + e.Message, "SitePositionUpd", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpGet, Route("SiteDel/{SiteID}/{UserID}/{RoleID}")]
		public HttpResponseMessage SiteDel(int SiteID, int UserID, int RoleID)
		{
			try
			{
				Int32 result;
				Site_BLL site_bll = new Site_BLL();
				#region RDD LoggerOperator
				LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
					LoggerOperator.Entity.SITE,
                    UserID, RoleID, -1,
					site_bll); lo.SetOldValue(SiteID);
				#endregion
				result = site_bll.SiteDel(UserID, SiteID);
				#region RDD LoggerOperator
				lo.StoreLog();
				#endregion
				site_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Site.SiteDel: " + e.Message, "SiteDel", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteDel: " + e.Message, "SiteDel", "Site", "Landscape.WebSite", e);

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
				Log.WriteError("ERROR SQL Site.SiteTenantGet: " + e.Message, "SiteTenantGet", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Site.SiteTenantGet: " + e.Message, "SiteTenantGet", "Site", "Landscape.WebSite", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpPost, Route("SiteFilterGet")]
        public HttpResponseMessage SiteFilterGet(SiteFilterRequest request)
        {
            Site_BLL site_bll = new Site_BLL();

            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                

                int totalPages;
                int totalCount;

                List<SiteFilterResultDTO> result = site_bll.SiteFilterGet(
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
                Log.WriteError("ERROR SQL Site.SiteFilterGet: " + e.Message, "SiteFilterGet", "Site", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Site.SiteFilterGet: " + e.Message, "SiteFilterGet", "Site", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (site_bll != null)
                    site_bll.CloseConnection();
            }
        }

    }
}