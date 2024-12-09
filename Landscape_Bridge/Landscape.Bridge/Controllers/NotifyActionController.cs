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
    [RoutePrefix("NotifyAction")]
    public class NotifyActionController : ApiController
    {
        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyActionGet")]
        public HttpResponseMessage NotifyActionGetAsync()
        {
            string command = core.getUrl($"NotifyAction/NotifyActionGet");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyActionLevelGet/{NotifyLevelID}")]
        public HttpResponseMessage NotifyActionLevelGetAsync(int NotifyLevelID)
        {
            string command = core.getUrl($"NotifyAction/NotifyActionLevelGet/{NotifyLevelID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("NotifyActionLevelUpd")]
        public HttpResponseMessage NotifyActionLevelUpdAsync(NotifyActionLevelParam Params)
        {
            StringContent parameter = core.Content<NotifyActionLevelParam>(Params);
            string command = core.getUrl("NotifyAction/NotifyActionLevelUpd");
            return bridge.CallPost(command, parameter);
        }
    }
}