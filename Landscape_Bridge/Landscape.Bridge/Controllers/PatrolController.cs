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
    [RoutePrefix("Patrol")]
    public class PatrolController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PatrolGet/{PageNumber}/{PageSize}")]
        public HttpResponseMessage PatrolGetAsync(int PageNumber, int PageSize)
        {
            string command = core.getUrl($"Patrol/PatrolGet/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("PatrolUpd")]
        public HttpResponseMessage PatrolUpdAsync(Patrol Item)
        {
            StringContent parameter = core.Content<Patrol>(Item);
            string command = core.getUrl("Patrol/PatrolUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("PatrolDel/{PatrolID}")]
        public HttpResponseMessage PatrolDelAsync(int PatrolID)
        {
            string command = core.getUrl($"Patrol/PatrolDel/{PatrolID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}