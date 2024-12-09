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
    [RoutePrefix("TicketPriority")]
    public class TicketPriorityController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("TicketPriorityGet")]
        public HttpResponseMessage TicketPriorityGetAsync()
        {
            string command = core.getUrl($"TicketPriority/TicketPriorityGet");
            return bridge.CallGet(command);
        }
    }
}