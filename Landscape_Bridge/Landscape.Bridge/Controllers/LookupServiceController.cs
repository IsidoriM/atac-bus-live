using CallBridge;
using corespace;
using Landscape.DB.DML;
using System.Net.Http;
using System.Web.Http;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("LookupService")]
    public class LookupServiceController : ApiController
    {

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("LookupServiceGet")]
        public HttpResponseMessage LogAcsFileImportGet()
        {
            string command = core.getUrl($"LookupService/LookupServiceGet");
            return bridge.CallGet(command);
        }

       
    }
}
