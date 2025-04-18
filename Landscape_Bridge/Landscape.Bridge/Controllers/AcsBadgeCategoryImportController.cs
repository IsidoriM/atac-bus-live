using CallBridge;
using corespace;
using Landscape.DB.DML;
using System.Net.Http;
using System.Web.Http;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsBadgeCategoryImport")]
    public class AcsBadgeCategoryImportController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("GetResponse/{RequestID}")]
        public HttpResponseMessage GetResponse(string RequestID)
        {
            string command = core.getUrl($"AcsBadgeCategoryImport/GetResponse/{RequestID}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("ImportFile")]
        public HttpResponseMessage ImportFile(AcsFile Item)
        {
            Item.UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl("AcsBadgeCategoryImport/ImportFile");
            return bridge.CallPost(command, core.Content<AcsFile>(Item));

        }
    }
}
