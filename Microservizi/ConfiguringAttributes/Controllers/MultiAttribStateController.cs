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

namespace Landscape.ConfiguringAttributes.Controllers
{
	[RoutePrefix("MultiAttribState")]
	public class MultiAttribStateController : ApiController
	{
        [HttpGet, Route("MultiAttribStateGet/{MultiAttribStateID}/{MultiAttribID}/{IconID}/{PageNumber}/{PageSize}/{MultiAttribStateName}/{MultiAttribName}")]
        public HttpResponseMessage MultiAttribStateGet(int MultiAttribStateID, int MultiAttribID, int IconID, int PageNumber, int PageSize, String MultiAttribStateName, String MultiAttribName)
		{
			try
			{
				List<MultiAttribState> result;
				MultiAttribState_BLL multiattribstate_bll = new MultiAttribState_BLL();
                result = multiattribstate_bll.MultiAttribStateGet(MultiAttribStateID, MultiAttribID, IconID, PageNumber, PageSize, DF.Str(MultiAttribStateName), DF.Str(MultiAttribName));
				multiattribstate_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL MultiAttribState.MultiAttribStateGet: " + e.Message, "MultiAttribStateGet", "MultiAttribState", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR MultiAttribState.MultiAttribStateGet: " + e.Message, "MultiAttribStateGet", "MultiAttribState", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpPost, Route("MultiAttribStateUpd")]
		public HttpResponseMessage MultiAttribStateUpd(MultiAttribState Item)
		{
			try
			{
				Int32 result;
				MultiAttribState_BLL multiattribstate_bll = new MultiAttribState_BLL();
				result = multiattribstate_bll.MultiAttribStateUpd(Item);
				multiattribstate_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL MultiAttribState.MultiAttribStateUpd: " + e.Message, "MultiAttribStateUpd", "MultiAttribState", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR MultiAttribState.MultiAttribStateUpd: " + e.Message, "MultiAttribStateUpd", "MultiAttribState", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpGet, Route("MultiAttribStateDel/{MultiAttribStateID}")]
		public HttpResponseMessage MultiAttribStateDel(int MultiAttribStateID)
		{
			try
			{
				Int32 result;
				MultiAttribState_BLL multiattribstate_bll = new MultiAttribState_BLL();
				result = multiattribstate_bll.MultiAttribStateDel(MultiAttribStateID);
				multiattribstate_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL MultiAttribState.MultiAttribStateDel: " + e.Message, "MultiAttribStateDel", "MultiAttribState", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR MultiAttribState.MultiAttribStateDel: " + e.Message, "MultiAttribStateDel", "MultiAttribState", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}
		

	}
}