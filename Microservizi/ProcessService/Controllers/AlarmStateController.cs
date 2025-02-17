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
	[RoutePrefix("AlarmState")]
	public class AlarmStateController : ApiController
	{
		//[AllowAnonymous] //[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
		[HttpGet, Route("AlarmStateGet/{AlarmStateID}")]
		public HttpResponseMessage AlarmStateGet(int AlarmStateID)
		{
			try
			{
				List<AlarmState> result;
				AlarmState_BLL alarmstate_bll = new AlarmState_BLL();
				result = alarmstate_bll.AlarmStateGet(AlarmStateID);
				alarmstate_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL AlarmState.AlarmStateGet: " + e.Message, "AlarmStateGet", "AlarmState", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR AlarmState.AlarmStateGet: " + e.Message, "AlarmStateGet", "AlarmState", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}


	}
}