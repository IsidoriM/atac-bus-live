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
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("ProcedureStepLog")]
    public class ProcedureStepLogController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("ProcedureStepLogNewGet/{TicketID}/{ProcedureLogID}")]
        public HttpResponseMessage ProcedureStepLogNewGetAsync(int TicketID, int ProcedureLogID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"ProcedureStepLog/ProcedureStepLogNewGet/{TicketID.ToString()}/{ProcedureLogID.ToString()}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator, Technician")]
        [HttpPost, Route("ProcedureStepLogUpd")]
        public HttpResponseMessage ProcedureStepLogUpdAsync(ProcedureStepLog Item)
        {
            procedureStepLog acs = new procedureStepLog()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };

            StringContent parameter = core.Content<procedureStepLog>(acs);
            string command = core.getUrl("ProcedureStepLog/ProcedureStepLogUpd");
            return bridge.CallPost(command, parameter);
        }

    }
}