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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Rule.RuleGet: " + e.Message, "RuleGet", "Rule", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Rule.RuleGet: " + e.Message, "RuleGet", "Rule", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Rule.RuleUpd: " + e.Message, "RuleUpd", "Rule", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Rule.RuleUpd: " + e.Message, "RuleUpd", "Rule", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL RuleIsOrUpd.RuleDel: " + e.Message, "RuleIsOrUpd", "Rule", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR RuleIsOrUpd.RuleDel: " + e.Message, "RuleIsOrUpd", "Rule", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Rule.RuleDel: " + e.Message, "RuleDel", "Rule", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Rule.RuleDel: " + e.Message, "RuleDel", "Rule", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}