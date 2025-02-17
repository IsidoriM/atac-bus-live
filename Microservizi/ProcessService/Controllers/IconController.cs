using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ProcessService.Controllers
{
	[RoutePrefix("Icon")]
	public class IconController : ApiController
	{
        [HttpGet, Route("IconGet/{IconID}/{GetImage}/{PageNumber}/{PageSize}/{IconName}")]
        public HttpResponseMessage IconGet(int IconID, int GetImage, int PageNumber, int PageSize, String IconName)
		{
			try
			{
				List<Icon> result;
				Icon_BLL icon_bll = new Icon_BLL();
                result = icon_bll.IconGet(IconID, GetImage==1, PageNumber, PageSize, DF.Str(IconName));
				icon_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Icon.IconGet: " + e.Message, "IconGet", "Icon", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Icon.IconGet: " + e.Message, "IconGet", "Icon", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpPost, Route("IconUpd")]
		public HttpResponseMessage IconUpd(Icon Item)
		{
			try
			{
				Int32 result;
				Icon_BLL icon_bll = new Icon_BLL();
				result = icon_bll.IconUpd(Item);
				icon_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Icon.IconUpd: " + e.Message, "IconUpd", "Icon", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Icon.IconUpd: " + e.Message, "IconUpd", "Icon", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpGet, Route("IconDel/{IconID}")]
		public HttpResponseMessage IconDel(int IconID)
		{
			try
			{
				Int32 result;
				Icon_BLL icon_bll = new Icon_BLL();
				result = icon_bll.IconDel(IconID);
				icon_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Icon.IconDel: " + e.Message, "IconDel", "Icon", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Icon.IconDel: " + e.Message, "IconDel", "Icon", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
		}
	}
}