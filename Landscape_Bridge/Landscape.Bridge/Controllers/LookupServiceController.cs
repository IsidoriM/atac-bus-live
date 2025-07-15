using CallBridge;
using corespace;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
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

       
    }
}
