using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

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
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ProcedureStepFileGet/{FileID}/{ProcedureID}/{ProcedureStepID}")]
        public HttpResponseMessage ProcedureStepFileGetAsync(int FileID, int ProcedureID, int ProcedureStepID)
        {
            string command = core.getUrl($"File/ProcedureStepFileGet/{FileID.ToString()}/{ProcedureID.ToString()}/{ProcedureStepID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TicketFileGet/{FileID}/{TicketID}")]
        public HttpResponseMessage TicketFileGetAsync(int FileID, int TicketID)
        {
            string command = core.getUrl($"File/TicketFileGet/{FileID.ToString()}/{TicketID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("FileDataGet/{FileID}")]
        public HttpResponseMessage FileDataGetAsync(int FileID)
        {
            string command = core.getUrl($"File/FileDataGet/{FileID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("FileUpd")]
        public HttpResponseMessage FileUpdAsync(File Item)
        {
            StringContent parameter = core.Content<File>(Item);
            string command = core.getUrl("File/FileUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("FileDel/{FileID}")]
        public HttpResponseMessage FileDelAsync(int FileID)
        {
            string command = core.getUrl($"File/FileDel/{FileID.ToString()}");
            return bridge.CallGet(command);

        }
    }
}