using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

namespace Landscape.Automation.Controllers
{
    [RoutePrefix("RuleAction")]
    public class RuleActionController : ApiController
    {
        // [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL RuleAction.RuleActionGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR RuleAction.RuleActionGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        // [Authorize(Roles = "Admin")]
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL RuleAction.RuleActionUpd: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR RuleAction.RuleActionUpd: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        // [Authorize(Roles = "Admin")]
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL RuleAction.RuleActionDel: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR RuleAction.RuleActionDel: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}