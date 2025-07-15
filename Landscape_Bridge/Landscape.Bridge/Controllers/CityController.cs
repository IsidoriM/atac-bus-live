using CallBridge;
using corespace;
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
            string command = core.getUrl($"City/CityGet");
            return this.CallGet(command);
        }

    }
}