using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.Automation.Controllers
{
    [RoutePrefix("RuleAction")]
    public class RuleActionController : ApiController
    {

        [HttpGet, Route("RuleActionGet/{RuleActionID}/{RuleActionRuleID}")]
        public HttpResponseMessage RuleActionGet(int RuleActionID, int RuleActionRuleID)
        {
            try
            {
                List<RuleAction> result;
                RuleAction_BLL RuleAction_bll = new RuleAction_BLL();
                result = RuleAction_bll.RuleActionGet(RuleActionID, RuleActionRuleID);
                RuleAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("RuleActionUpd")]
        public HttpResponseMessage RuleActionUpd(RuleAction Item)
        {
            try
            {
                Int32 result;
                RuleAction_BLL RuleAction_bll = new RuleAction_BLL();
                result = RuleAction_bll.RuleActionUpd(Item);
                RuleAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("RuleActionDel/{RuleActionID}")]
        public HttpResponseMessage RuleActionDel(int RuleActionID)
        {
            try
            {
                Int32 result;
                RuleAction_BLL RuleAction_bll = new RuleAction_BLL();
                result = RuleAction_bll.RuleActionDel(RuleActionID);
                RuleAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}