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
    [RoutePrefix("TicketStatus")]
    public class TicketStatusController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("TicketStatusGet")]
        public HttpResponseMessage TicketStatusGetAsync()
        {
            string command = core.getUrl($"TicketStatus/TicketStatusGet");
            return bridge.CallGet(command);
        }
    }
}