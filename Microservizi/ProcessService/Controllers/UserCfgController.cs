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
	[RoutePrefix("UserCfg")]
	public class UserCfgController : ApiController
	{
		[HttpGet, Route("UserCfgGet/{UserID}/{UserCfgPageName}")]
		public HttpResponseMessage UserCfgGet(int UserID, string UserCfgPageName)
		{
			try
			{
				List<UserCfg> result;
				UserCfg_BLL role_bll = new UserCfg_BLL();
				result = role_bll.UserCfgGet(UserID, DF.Str(UserCfgPageName));
				role_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL UserCfgGet.UserCfgGet: " + e.Message, "UserCfgGet", "UserCfg", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR UserCfgGet.UserCfgGet: " + e.Message, "UserCfgGet", "UserCfg", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
		}

		[HttpPost, Route("UserCfgUpd")]
		public HttpResponseMessage UserCfgUpd(UserCfgUpdParam Item)
		{
			try
			{
				Int32 result;
				UserCfg_BLL role_bll = new UserCfg_BLL();
				result = role_bll.UserCfgUpd(Item);
				role_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Role.UserCfgUpd: " + e.Message, "UserCfgUpd", "Role", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Role.UserCfgUpd: " + e.Message, "UserCfgUpd", "Role", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
		}

		[HttpPost, Route("UserCfgAllUpd")]
		public HttpResponseMessage UserCfgAllUpd(UserCfgAllUpdParam Item)
		{
			try
			{
				Int32 result;
				UserCfg_BLL role_bll = new UserCfg_BLL();
				result = role_bll.UserCfgAllUpd(Item);
				role_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Role.UserCfgAllUpd: " + e.Message, "UserCfgAllUpd", "Role", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Role.UserCfgAllUpd: " + e.Message, "UserCfgAllUpd", "Role", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}
	}
}