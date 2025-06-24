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
    [RoutePrefix("StatusAlert")]
    public class StatusAlertController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("StatusAlertGet/{SiteID}")]
        public HttpResponseMessage StatusAlertGetAsync(int SiteID)
        {
            string command = core.getUrl($"StatusAlert/StatusAlertGet/{SiteID.ToString()}/{Global.GetCurrentUserID(this)}");
            return bridge.CallGet(command);
        }
    }
}
