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
    [RoutePrefix("RuleCondition")]
    public class RuleConditionController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("RuleConditionGet/{RuleConditionID}/{RuleConditionRuleID}")]
        public HttpResponseMessage RuleConditionGetAsync(int RuleConditionID, int RuleConditionRuleID)
        {
            try
            {
                string command = core.getUrl($"RuleCondition/RuleConditionGet/{RuleConditionID.ToString()}/{RuleConditionRuleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("RuleConditionUpd")]
        public HttpResponseMessage RuleConditionUpdAsync(RuleCondition Item)
        {
            

            try
            {
                StringContent parameter = core.Content<RuleCondition>(Item);
                string command = core.getUrl("RuleCondition/RuleConditionUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("RuleConditionDel/{RuleConditionID}")]
        public HttpResponseMessage RuleConditionDelAsync(int RuleConditionID)
        {
            try
            {
                string command = core.getUrl($"RuleCondition/RuleConditionDel/{RuleConditionID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}