using CallBridge;
using corespace;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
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
        public HttpResponseMessage LookupServiceGet()
        {
            try
            {
                string command = core.getUrl($"LookupService/LookupServiceGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }

        [CustomAuthorize]
        [HttpGet, Route("LookupAuditTrailGet")]
        public HttpResponseMessage LookupAuditTrailGet()
        {
            string command = core.getUrl($"LookupService/LookupAuditTrailGet");
            return this.CallGet(command);
        }


    }
}
