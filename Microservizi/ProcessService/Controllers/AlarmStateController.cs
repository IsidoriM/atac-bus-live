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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}