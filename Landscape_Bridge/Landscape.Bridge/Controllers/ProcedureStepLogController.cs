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
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"ProcedureStepLog/ProcedureStepLogNewGet/{TicketID.ToString()}/{ProcedureLogID.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, Operator, Technician")]
        [HttpPost, Route("ProcedureStepLogUpd")]
        public HttpResponseMessage ProcedureStepLogUpdAsync(ProcedureStepLog Item)
        {

            try
            {
                procedureStepLog acs = new procedureStepLog()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };

                StringContent parameter = core.Content<procedureStepLog>(acs);
                string command = core.getUrl("ProcedureStepLog/ProcedureStepLogUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

    }
}