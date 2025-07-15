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
    [RoutePrefix("RuleAction")]
    public class RuleActionController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("RuleActionGet/{RuleActionID}/{RuleActionRuleID}")]
        public HttpResponseMessage RuleActionGetAsync(int RuleActionID, int RuleActionRuleID)
        {
            try
            {
                string command = core.getUrl($"RuleAction/RuleActionGet/{RuleActionID.ToString()}/{RuleActionRuleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("RuleActionUpd")]
        public HttpResponseMessage RuleActionUpdAsync(RuleAction Item)
        {
            try
            {
                StringContent parameter = core.Content<RuleAction>(Item);
                string command = core.getUrl("RuleAction/RuleActionUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("RuleActionDel/{RuleActionID}")]
        public HttpResponseMessage RuleActionDelAsync(int RuleActionID)
        {
           

            try
            {
                string command = core.getUrl($"RuleAction/RuleActionDel/{RuleActionID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}