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
	[RoutePrefix("AlarmState")]
	public class AlarmStateController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
		[HttpGet, Route("AlarmStateGet/{AlarmStateID}")]
		public HttpResponseMessage AlarmStateGetAsync(int AlarmStateID)
		{
            string command = core.getUrl($"AlarmState/AlarmStateGet/{AlarmStateID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}