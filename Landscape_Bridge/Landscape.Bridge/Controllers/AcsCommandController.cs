using CallBridge;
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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsCommand")]
    public class AcsCommandController : ApiController
    {
        [Authorize(Roles = "System")]
        [HttpGet, Route("AcsCommandGet/{Param}")]
        public HttpResponseMessage AcsCommandGetAsync(int Param)
        {
            string command = core.getUrl($"AcsCommand/AcsCommandGet/{Param.ToString()}");
            return bridge.CallGet(command);

        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("AcsCommandDel/{AcsCommandID}")]
        public HttpResponseMessage AcsCommandDelAsync(int AcsCommandID)
        {
            string command = core.getUrl($"AcsCommand/AcsCommandDel/{AcsCommandID.ToString()}");
            return bridge.CallGet(command);

        }


    }
}
