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

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyLevelAllow")]
    public class NotifyLevelAllowController : ApiController
	{
		//[AllowAnonymous] //[Authorize(Roles= "Admin, Operator")]
        [HttpGet, Route("NotifyLevelAllowAttribGet/{DeviceID}")]
        public HttpResponseMessage NotifyLevelAllowAttribGet(int DeviceID)
		{
			try
			{
                List<NotifyLevelAllow> result;
                NotifyLevelAllow_BLL level_bll = new NotifyLevelAllow_BLL();
                result = level_bll.NotifyLevelAllowAttribGet(DeviceID);
                level_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
                Log.WriteError("ERROR SQL NotifyLevelAllow.NotifyLevelAllowGet: " + e.Message, "NotifyLevelAllowAttribGet", "NotifyLevelAllow", "Landscape.AlarmNotifications", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
                Log.WriteError("ERROR NotifyLevelAllow.NotifyLevelAllowGet: " + e.Message, "NotifyLevelAllowAttribGet", "NotifyLevelAllow", "Landscape.AlarmNotifications", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}
	}
}