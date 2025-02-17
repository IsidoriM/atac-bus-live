using CallBridge;
using corespace;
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
            string command = core.getUrl($"City/CityGet");
            return bridge.CallGet(command);
        }

    }
}