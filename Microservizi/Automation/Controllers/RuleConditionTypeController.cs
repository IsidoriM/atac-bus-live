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
    [RoutePrefix("RuleConditionType")]
    public class RuleConditionTypeController : ApiController
    {
        [HttpGet, Route("RuleConditionTypeGet/{RuleConditionTypeID}/{RuleConditionTypeDataTypeID}")]
        public HttpResponseMessage RuleConditionTypeGet(int RuleConditionTypeID, int RuleConditionTypeDataTypeID)
        {
            try
            {
                List<RuleConditionType> result;
                RuleConditionType_BLL RuleConditionType_bll = new RuleConditionType_BLL();
                result = RuleConditionType_bll.RuleConditionTypeGet(RuleConditionTypeID, RuleConditionTypeDataTypeID);
                RuleConditionType_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL RuleConditionType.RuleConditionTypeGet: " + e.Message, "RuleConditionTypeGet", "RuleConditionType", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR RuleConditionType.RuleConditionTypeGet: " + e.Message, "RuleConditionTypeGet", "RuleConditionType", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}