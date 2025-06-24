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
    [RoutePrefix("NotifylevelGroup")]
    public class NotifyLevelGroupController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("NotifyLevelGroupGet/{NotifyLevelID}")]
        public HttpResponseMessage NotifyLevelGroupGetAsync(int NotifyLevelID)
        {
            string command = core.getUrl($"NotifylevelGroup/NotifyLevelGroupGet/{Global.GetCurrentUserID(this)}");
            return bridge.CallGet(command);
        }
    }
}