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
            string command = core.getUrl($"RuleAction/RuleActionGet/{RuleActionID.ToString()}/{RuleActionRuleID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("RuleActionUpd")]
        public HttpResponseMessage RuleActionUpdAsync(RuleAction Item)
        {
            StringContent parameter = core.Content<RuleAction>(Item);
            string command = core.getUrl("RuleAction/RuleActionUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("RuleActionDel/{RuleActionID}")]
        public HttpResponseMessage RuleActionDelAsync(int RuleActionID)
        {
            string command = core.getUrl($"RuleAction/RuleActionDel/{RuleActionID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}