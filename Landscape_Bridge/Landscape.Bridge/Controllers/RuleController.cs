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
    [RoutePrefix("Rule")]
    public class RuleController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("RuleGet/{RuleID}/{RuleSiteID}/{PageNumber}/{PageSize}/{RuleName}")]
        public HttpResponseMessage RuleGetAsync(int RuleID, int RuleSiteID, int PageNumber, int PageSize, String RuleName)
        {
            try
            {
                string command = core.getUrl($"Rule/RuleGet/{RuleID.ToString()}/{RuleSiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{RuleName}/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("RuleUpd")]
        public HttpResponseMessage RuleUpdAsync(Rule Item)
        {
            

            try
            {
                rule acs = new rule()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<rule>(acs);
                string command = core.getUrl("Rule/RuleUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("RuleIsOrUpd/{RuleID}/{RuleIsOR}")]
        public HttpResponseMessage RuleIsOrUpdAsync(int RuleID, int RuleIsOR)
        {
           

            try
            {
                string command = core.getUrl($"Rule/RuleIsOrUpd/{RuleID.ToString()}/{RuleIsOR.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("RuleDel/{RuleID}")]
        public HttpResponseMessage RuleDelAsync(int RuleID)
        {
           

            try
            {
                string command = core.getUrl($"Rule/RuleDel/{RuleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}