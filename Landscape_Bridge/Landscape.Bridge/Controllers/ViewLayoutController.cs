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
    [RoutePrefix("ViewLayout")]
    public class ViewLayoutController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ViewLayoutGet/{ViewLayoutID}/{ViewLayoutName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage ViewLayoutGetAsync(int ViewLayoutID, String ViewLayoutName, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"ViewLayout/ViewLayoutGet/{ViewLayoutID.ToString()}/{ViewLayoutName}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }
    }
}