using CallBridge;
using corespace;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Web.Http;
using Landscape.Bridge.Helpers;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("LogAcsFileImport")]
    public class LogAcsFileImportController : ApiController
    {

        [CustomAuthorize]
        [HttpGet, Route("LogAcsFileImportGet/{Logger}")]
        public HttpResponseMessage LogAcsFileImportGet(string Logger)
        {
            try
            {
                string command = core.getUrl($"LogAcsFileImport/LogAcsFileImportGet/{Logger}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [CustomAuthorize]
        [HttpGet, Route("LogAcsFileImportDetailGet/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDetailGet(string importLogId)
        {
            try
            {
                string command = core.getUrl($"LogAcsFileImport/LogAcsFileImportDetailGet/{importLogId}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [CustomAuthorize]
        [HttpGet, Route("LogAcsFileImportDownloadFile/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDownloadFile(string importLogId)
        {
            try
            {
                string command = core.getUrl($"LogAcsFileImport/LogAcsFileImportDownloadFile/{importLogId}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [CustomAuthorize]
        [HttpGet, Route("LogAcsFileImportDownloadFileError/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDownloadFileError(string importLogId)
        {
            string command = core.getUrl($"LogAcsFileImport/LogAcsFileImportDownloadFileError/{importLogId}");
            return this.CallGet(command);
        }
    }
}
