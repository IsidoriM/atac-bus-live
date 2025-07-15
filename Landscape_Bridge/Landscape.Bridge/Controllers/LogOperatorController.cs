using CallBridge;
using CallingClasses;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("LogOperator")]
    public class LogOperatorController : ApiController
    {

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("LogOperatorGet")]
        public HttpResponseMessage LogOperatorGetAsync(LogOperatorGetParam Params)
        {
            try
            {
                logOperatorGetParam acs = new logOperatorGetParam()
                {
                    item = Params,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this),
                    TenantID = -1,
                };
                StringContent parameter = core.Content<logOperatorGetParam>(acs);
                string command = core.getUrl("LogOperator/LogOperatorGet");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpPost, Route("LogOperatorUpd")]
        public HttpResponseMessage LogOperatorUpdAsync(LogOperator Item)
        {
            try
            {
                StringContent parameter = core.Content<LogOperator>(Item);
                string command = core.getUrl("LogOperator/LogOperatorUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}
