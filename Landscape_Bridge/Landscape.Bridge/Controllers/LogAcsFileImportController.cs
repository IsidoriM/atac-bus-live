using CallBridge;
using corespace;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Microsoft.Extensions.Logging;
using System;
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

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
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

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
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
    }
}
