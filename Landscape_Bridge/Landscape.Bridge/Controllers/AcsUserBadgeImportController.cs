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
        [HttpGet, Route("LogAcsFileImportGet/{Logger}")]
        public HttpResponseMessage LogAcsFileImportGet(string Logger)
        {
            string command = core.getUrl($"AcsUserBadgeImport/LogAcsFileImportGet/{Logger}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("LogAcsFileImportDetailGet/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDetailGet(string importLogId)
        {
            string command = core.getUrl($"AcsUserBadgeImport/LogAcsFileImportDetailGet/{importLogId}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("LogAcsFileImportDownloadFile/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDownloadFile(string importLogId)
        {
            string command = core.getUrl($"AcsUserBadgeImport/LogAcsFileImportDownloadFile/{importLogId}");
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
