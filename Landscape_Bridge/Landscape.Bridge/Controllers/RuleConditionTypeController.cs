using CallBridge;
using corespace;
using Landscape.DB.DML;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Results;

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
            HttpResponseMessage http = null;
            return bridge.CallGet(command);
            //HttpResponseMessage response = bridge.CallGet(command);
            //if (response != null)
            //{
            //    var _response = response.Content.ReadAsStringAsync();
            //    if (response.StatusCode.Equals(HttpStatusCode.OK))
            //    {
            //        List<RuleConditionType> generateResponce = JsonConvert.DeserializeObject<List<RuleConditionType>>(_response.Result);
            //        Log.WriteError("ESECUZIONE RuleConditionType.RuleConditionTypeGet: " + generateResponce.Count);

            //        http = Request.CreateResponse(HttpStatusCode.OK, generateResponce);
            //    }
            //    else { http = response; }
            //}
            //return http;
        }
    }
}