using CallBridge;
using corespace;
using Landscape.DB.DAL;
using System;
using System.Net.Http;
using System.Web.Http;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("City")]
	public class CityController : ApiController
	{
		[CustomAuthorize]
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