using CallBridge;
using CallingClasses;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("File")]
    public class FileController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("ProcedureStepFileGet/{FileID}/{ProcedureID}/{ProcedureStepID}")]
        public HttpResponseMessage ProcedureStepFileGetAsync(int FileID, int ProcedureID, int ProcedureStepID)
        {
            try
            {
                string command = core.getUrl($"File/ProcedureStepFileGet/{FileID.ToString()}/{ProcedureID.ToString()}/{ProcedureStepID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [CustomAuthorize]
        [HttpGet, Route("TicketFileGet/{FileID}/{TicketID}")]
        public HttpResponseMessage TicketFileGetAsync(int FileID, int TicketID)
        {
            

            try
            {
                string command = core.getUrl($"File/TicketFileGet/{FileID.ToString()}/{TicketID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("FileDataGet/{FileID}")]
        public HttpResponseMessage FileDataGetAsync(int FileID)
        {
            try
            {
                string command = core.getUrl($"File/FileDataGet/{FileID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("FileUpd")]
        public HttpResponseMessage FileUpdAsync(File Item)
        {
            try
            {
                StringContent parameter = core.Content<File>(Item);
                string command = core.getUrl("File/FileUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

        [CustomAuthorize]
        [HttpGet, Route("FileDel/{FileID}")]
        public HttpResponseMessage FileDelAsync(int FileID)
        {
            try
            {
                string command = core.getUrl($"File/FileDel/{FileID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            

        }
    }
}