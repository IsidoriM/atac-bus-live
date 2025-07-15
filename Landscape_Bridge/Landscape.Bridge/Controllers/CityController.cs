using CallBridge;
using corespace;
using Landscape.DB.DAL;
using System;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("City")]
	public class CityController : ApiController
	{
		[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
		[HttpGet, Route("CityGet")]
		public HttpResponseMessage CityGetAsync()
		{
            try
            {
                string command = core.getUrl($"City/CityGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

    }
}