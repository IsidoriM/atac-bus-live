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
    [RoutePrefix("RuleCondition")]
    public class RuleConditionController : ApiController
    {
        [HttpGet, Route("RuleConditionGet/{RuleConditionID}/{RuleConditionRuleID}")]
        public HttpResponseMessage RuleConditionGet(int RuleConditionID, int RuleConditionRuleID)
        {
            try
            {
                List<RuleCondition> result;
                RuleCondition_BLL RuleCondition_bll = new RuleCondition_BLL();
                result = RuleCondition_bll.RuleConditionGet(RuleConditionID, RuleConditionRuleID);
                RuleCondition_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL RuleCondition.RuleConditionGet: " + e.Message, "RuleConditionGet", "RuleCondition", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR RuleCondition.RuleConditionGet: " + e.Message, "RuleConditionGet", "RuleCondition", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("RuleConditionUpd")]
        public HttpResponseMessage RuleConditionUpd(RuleCondition Item)
        {
            try
            {
                Int32 result;
                RuleCondition_BLL RuleCondition_bll = new RuleCondition_BLL();
                result = RuleCondition_bll.RuleConditionUpd(Item);
                RuleCondition_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL RuleCondition.RuleConditionUpd: " + e.Message, "RuleConditionUpd", "RuleCondition", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR RuleCondition.RuleConditionUpd: " + e.Message, "RuleConditionUpd", "RuleCondition", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("RuleConditionDel/{RuleConditionID}")]
        public HttpResponseMessage RuleConditionDel(int RuleConditionID)
        {
            try
            {
                Int32 result;
                RuleCondition_BLL RuleCondition_bll = new RuleCondition_BLL();
                result = RuleCondition_bll.RuleConditionDel(RuleConditionID);
                RuleCondition_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL RuleCondition.RuleConditionDel: " + e.Message, "RuleConditionDel", "RuleCondition", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR RuleCondition.RuleConditionDel: " + e.Message, "RuleConditionDel", "RuleCondition", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}