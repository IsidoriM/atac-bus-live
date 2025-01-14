using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

namespace Landscape.NotUsed.Controllers
{
	[RoutePrefix("Auth")]
	public class AuthController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
		[HttpGet, Route("AuthGet/{AuthID}")]
		public HttpResponseMessage AuthGet(int AuthID)
		{
			try
			{
				List<Auth> result;
				Auth_BLL auth_bll = new Auth_BLL();
				result = auth_bll.AuthGet(AuthID);
				auth_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Auth.AuthGet: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Auth.AuthGet: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[Authorize(Roles="Admin")]
		[HttpPost, Route("AuthUpd")]
		public HttpResponseMessage AuthUpd(Auth Item)
		{
			try
			{
				Int32 result;
				Auth_BLL auth_bll = new Auth_BLL();
				result = auth_bll.AuthUpd(Item);
				auth_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Auth.AuthUpd: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Auth.AuthUpd: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[Authorize(Roles="Admin")]
		[HttpGet, Route("AuthDel/{AuthID}")]
		public HttpResponseMessage AuthDel(int AuthID)
		{
			try
			{
				Int32 result;
				Auth_BLL auth_bll = new Auth_BLL();
				result = auth_bll.AuthDel(AuthID);
				auth_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Auth.AuthDel: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Auth.AuthDel: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}


	}
}