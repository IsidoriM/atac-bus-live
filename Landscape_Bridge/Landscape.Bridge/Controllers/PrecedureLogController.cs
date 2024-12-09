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
    [RoutePrefix("ProcedureLog")]
    public class ProcedureLogController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("ProcedureLogNewGet/{TicketID}/{DeviceID}/{MultiAttribStateID}/{StatusUpdate}")]
        public HttpResponseMessage ProcedureLogNewGetAsync(int TicketID, int DeviceID, int MultiAttribStateID, String StatusUpdate)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"ProcedureLog/ProcedureLogNewGet/{TicketID.ToString()}/{DeviceID.ToString()}/{MultiAttribStateID.ToString()}/{StatusUpdate}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}