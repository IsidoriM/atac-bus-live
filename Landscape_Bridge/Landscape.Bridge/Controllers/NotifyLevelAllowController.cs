using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyLevelAllow")]
    public class NotifyLevelAllowController : ApiController
	{
		[Authorize(Roles= "Admin, Operator")]
        [HttpGet, Route("NotifyLevelAllowAttribGet/{DeviceID}")]
        public HttpResponseMessage NotifyLevelAllowAttribGetAsync(int DeviceID)
		{
            string command = core.getUrl($"NotifyLevelAllow/NotifyLevelAllowAttribGet/{DeviceID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}