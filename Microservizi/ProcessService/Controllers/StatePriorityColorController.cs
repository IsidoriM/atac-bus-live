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

namespace Landscape.ProcessService.Controllers
{
	[RoutePrefix("StatePriorityColor")]
	public class StatePriorityColorController : ApiController
	{
        [HttpGet, Route("StatePriorityColorGet/{StatePriorityColorID}/{PageNumber}/{PageSize}/{StatePriorityName}/{UserID}")]
        public HttpResponseMessage StatePriorityColorGet(int StatePriorityColorID, int PageNumber, int PageSize, String StatePriorityName, int UserID)
		{
			try
			{
				List<StatePriorityColor> result;
				StatePriorityColor_BLL stateprioritycolor_bll = new StatePriorityColor_BLL();
                result = stateprioritycolor_bll.StatePriorityColorGet(UserID, StatePriorityColorID, PageNumber, PageSize, DF.Str(StatePriorityName));
				stateprioritycolor_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL StatePriorityColor.StatePriorityColorGet: " + e.Message, "StatePriorityColorGet", "StatePriorityColor", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR StatePriorityColor.StatePriorityColorGet: " + e.Message, "StatePriorityColorGet", "StatePriorityColor", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpPost, Route("StatePriorityColorUpd")]
		public HttpResponseMessage StatePriorityColorUpd(StatePriorityColor Item)
		{
			try
			{
				Int32 result;
				StatePriorityColor_BLL stateprioritycolor_bll = new StatePriorityColor_BLL();
				result = stateprioritycolor_bll.StatePriorityColorUpd(Item);
				stateprioritycolor_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL StatePriorityColor.StatePriorityColorUpd: " + e.Message, "StatePriorityColorUpd", "StatePriorityColor", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR StatePriorityColor.StatePriorityColorUpd: " + e.Message, "StatePriorityColorUpd", "StatePriorityColor", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpGet, Route("StatePriorityColorDel/{StatePriorityColorID}")]
		public HttpResponseMessage StatePriorityColorDel(int StatePriorityColorID)
		{
			try
			{
				Int32 result;
				StatePriorityColor_BLL stateprioritycolor_bll = new StatePriorityColor_BLL();
				result = stateprioritycolor_bll.StatePriorityColorDel(StatePriorityColorID);
				stateprioritycolor_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL StatePriorityColor.StatePriorityColorDel: " + e.Message, "StatePriorityColorDel", "StatePriorityColor", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR StatePriorityColor.StatePriorityColorDel: " + e.Message, "StatePriorityColorDel", "StatePriorityColor", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
		}
	}
}