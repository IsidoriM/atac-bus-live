using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.LogController;

namespace Landscape.Automation.Controllers
{
    [RoutePrefix("Rule")]
    public class RuleController : ApiController
    {
 
        [HttpGet, Route("RuleGet/{RuleID}/{RuleSiteID}/{PageNumber}/{PageSize}/{RuleName}/{tenant}")]
        public HttpResponseMessage RuleGet(int RuleID, int RuleSiteID, int PageNumber, int PageSize, String RuleName, int UserID)
        {
            try
            {
                List<Rule> result;
                Rule_BLL Rule_bll = new Rule_BLL();
                //var UserID = Global.GetCurrentTenantID(this);
                result = Rule_bll.RuleGet(RuleID, RuleSiteID, PageNumber, PageSize, DF.Str(RuleName), UserID);
                Rule_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("RuleUpd")]
        public HttpResponseMessage RuleUpd(rule Item)
        {
            try
            {
                /*
                 NON GESTITO: La pagina deve passare il tenant da una dropdown
                 

                Int32 result;
                Rule_BLL Rule_bll = new Rule_BLL();
                result = Rule_bll.RuleUpd(Item.item, Item.UserID);
                Rule_bll.CloseConnection();*/
                return Request.CreateResponse(HttpStatusCode.OK, -1);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("RuleIsOrUpd/{RuleID}/{RuleIsOR}")]
        public HttpResponseMessage RuleIsOrUpd(int RuleID, int RuleIsOR)
        {
            try
            {
                Int32 result;
                Rule_BLL Rule_bll = new Rule_BLL();
                result = Rule_bll.RuleIsOrUpd(RuleID, RuleIsOR == 1);
                Rule_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("RuleDel/{RuleID}")]
        public HttpResponseMessage RuleDel(int RuleID)
        {
            try
            {
                Int32 result;
                Rule_BLL Rule_bll = new Rule_BLL();
                result = Rule_bll.RuleDel(RuleID);
                Rule_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}