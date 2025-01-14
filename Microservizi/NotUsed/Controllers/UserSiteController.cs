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
	[RoutePrefix("UserSite")]
	public class UserSiteController : ApiController
	{
        //DA ELIMINARE

		//[Authorize(Roles="Admin")]
  //      [HttpGet, Route("UserSiteGet/{UserSiteUserID}")]
  //      public HttpResponseMessage UserSiteGet(int UserSiteUserID)
		//{
		//	try
		//	{
		//		List<UserSite> result;
		//		UserSite_BLL usersite_bll = new UserSite_BLL();
  //              result = usersite_bll.UserSiteGet(UserSiteUserID);
		//		usersite_bll.CloseConnection();
		//		return Request.CreateResponse(HttpStatusCode.OK, result);
		//	}
		//	catch (SqlException e)
		//	{
		//		Log.WriteError("ERROR SQL UserSite.UserSiteGet: " + e.Message);

		//		if (ONE_Config.DebugMode)
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
		//		else
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
		//	}
		//	catch (Exception e)
		//	{
		//		Log.WriteError("ERROR UserSite.UserSiteGet: " + e.Message);

		//		if (ONE_Config.DebugMode)
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
		//		else
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
		//	}

		//}

		//[Authorize(Roles="Admin")]
		//[HttpPost, Route("UserSiteUpd")]
		//public HttpResponseMessage UserSiteUpd(UserSite Item)
		//{
		//	try
		//	{
		//		Int32 result;
		//		UserSite_BLL usersite_bll = new UserSite_BLL();
		//		result = usersite_bll.UserSiteUpd(Item);
		//		usersite_bll.CloseConnection();
		//		return Request.CreateResponse(HttpStatusCode.OK, result);
		//	}
		//	catch (SqlException e)
		//	{
		//		Log.WriteError("ERROR SQL UserSite.UserSiteUpd: " + e.Message);

		//		if (ONE_Config.DebugMode)
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
		//		else
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
		//	}
		//	catch (Exception e)
		//	{
		//		Log.WriteError("ERROR UserSite.UserSiteUpd: " + e.Message);

		//		if (ONE_Config.DebugMode)
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
		//		else
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
		//	}

		//}

		//[Authorize(Roles="Admin")]
		//[HttpGet, Route("UserSiteDel/{UserID}")]
  //      public HttpResponseMessage UserSiteDel(int UserID)
		//{
		//	try
		//	{
		//		Int32 result;
		//		UserSite_BLL usersite_bll = new UserSite_BLL();
  //              result = usersite_bll.UserSiteDel(UserID);
		//		usersite_bll.CloseConnection();
		//		return Request.CreateResponse(HttpStatusCode.OK, result);
		//	}
		//	catch (SqlException e)
		//	{
		//		Log.WriteError("ERROR SQL UserSite.UserSiteDel: " + e.Message);

		//		if (ONE_Config.DebugMode)
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
		//		else
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
		//	}
		//	catch (Exception e)
		//	{
		//		Log.WriteError("ERROR UserSite.UserSiteDel: " + e.Message);

		//		if (ONE_Config.DebugMode)
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
		//		else
		//			return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
		//	}

		//}


	}
}