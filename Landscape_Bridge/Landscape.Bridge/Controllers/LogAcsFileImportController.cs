using CallBridge;
using corespace;
using Landscape.DB.DML;
using System.Net.Http;
using System.Web.Http;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("LogAcsFileImport")]
    public class LogAcsFileImportController : ApiController
    {

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("LogAcsFileImportGet/{Logger}")]
        public HttpResponseMessage LogAcsFileImportGet(string Logger)
        {
            string command = core.getUrl($"LogAcsFileImport/LogAcsFileImportGet/{Logger}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("LogAcsFileImportDetailGet/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDetailGet(string importLogId)
        {
            string command = core.getUrl($"LogAcsFileImport/LogAcsFileImportDetailGet/{importLogId}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("LogAcsFileImportDownloadFile/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDownloadFile(string importLogId)
        {
            string command = core.getUrl($"LogAcsFileImport/LogAcsFileImportDownloadFile/{importLogId}");
            return bridge.CallGet(command);
        }
    }
}
