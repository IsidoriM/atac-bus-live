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

namespace Landscape.Automation.Controllers
{
	[RoutePrefix("CommandType")]
	public class CommandTypeController : ApiController
	{
        [HttpGet, Route("CommandTypeGet/{CommandTypeID}/{PageNumber}/{PageSize}/{CommandTypeName}")]
        public HttpResponseMessage CommandTypeGet(int CommandTypeID, int PageNumber, int PageSize, String CommandTypeName)
		{
			try
			{
				List<CommandType> result;
				CommandType_BLL commandtype_bll = new CommandType_BLL();
                result = commandtype_bll.CommandTypeGet(CommandTypeID, PageNumber, PageSize, DF.Str(CommandTypeName));
				commandtype_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL CommandType.CommandTypeGet: " + e.Message, "CommandTypeGet", "CommandType", "Landscape.Automation", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR CommandType.CommandTypeGet: " + e.Message, "CommandTypeGet", "CommandType", "Landscape.Automation", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpPost, Route("CommandTypeUpd")]
		public HttpResponseMessage CommandTypeUpd(Landscape.DB.DML.CommandType Item)
		{
			try
			{
				Int32 result;
				CommandType_BLL commandtype_bll = new CommandType_BLL();
				result = commandtype_bll.CommandTypeUpd(Item);
				commandtype_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL CommandType.CommandTypeUpd: " + e.Message, "CommandTypeUpd", "CommandType", "Landscape.Automation", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR CommandType.CommandTypeUpd: " + e.Message, "CommandTypeUpd", "CommandType", "Landscape.Automation", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpGet, Route("CommandTypeDel/{CommandTypeID}")]
		public HttpResponseMessage CommandTypeDel(int CommandTypeID)
		{
			try
			{
				Int32 result;
				CommandType_BLL commandtype_bll = new CommandType_BLL();
				result = commandtype_bll.CommandTypeDel(CommandTypeID);
				commandtype_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL CommandType.CommandTypeDel: " + e.Message, "CommandTypeDel", "CommandType", "Landscape.Automation", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR CommandType.CommandTypeDel: " + e.Message, "CommandTypeDel", "CommandType", "Landscape.Automation", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}


	}
}