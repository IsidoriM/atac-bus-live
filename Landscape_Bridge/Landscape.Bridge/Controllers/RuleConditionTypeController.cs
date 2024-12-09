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
    [RoutePrefix("RuleConditionType")]
    public class RuleConditionTypeController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("RuleConditionTypeGet/{RuleConditionTypeID}/{RuleConditionTypeDataTypeID}")]
        public HttpResponseMessage RuleConditionTypeGetAsync(int RuleConditionTypeID, int RuleConditionTypeDataTypeID)
        {
            string command = core.getUrl($"RuleConditionType/RuleConditionTypeGet/{RuleConditionTypeID.ToString()}/{RuleConditionTypeDataTypeID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}