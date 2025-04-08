using CallBridge;
using corespace;
using Landscape.DB.DML;
using System.Net.Http;
using System.Web.Http;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsUserBadgeImport")]
    public class AcsUserBadgeImportController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("GetResponse/{RequestID}")]
        public HttpResponseMessage GetResponse(string RequestID)
        {
            string command = core.getUrl($"AcsUserBadgeImport/GetResponse/{RequestID}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("ProcessFile/{RequestID}")]
        public HttpResponseMessage ProcessFile(string RequestID)
        {
            string command = core.getUrl($"AcsUserBadgeImport/ProcessFile/{RequestID}/{Global.GetCurrentUserID(this)}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("ImportFile")]
        public HttpResponseMessage ImportFile(AcsFile Item)
        {
            Item.UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl("AcsUserBadgeImport/ImportFile");
            return bridge.CallPost(command, core.Content<AcsFile>(Item));

        }
    }
}
