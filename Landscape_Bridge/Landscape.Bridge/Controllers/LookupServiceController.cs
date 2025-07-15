using CallBridge;
using corespace;
using Landscape.DB.DML;
using System.Net.Http;
using System.Web.Http;
using Landscape.Bridge.Helpers;



namespace Landscape.Server.Controllers
{
    [RoutePrefix("LookupService")]
    public class LookupServiceController : ApiController
    {

        [CustomAuthorize]
        [HttpGet, Route("LookupServiceGet")]
        public HttpResponseMessage LogAcsFileImportGet()
        {
            string command = core.getUrl($"LookupService/LookupServiceGet");
            return this.CallGet(command);
        }

       
    }
}
