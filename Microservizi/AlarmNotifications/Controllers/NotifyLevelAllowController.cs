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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}