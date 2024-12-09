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
    [RoutePrefix("Sked")]
    public class SkedController : ApiController
    {
        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("SkedUpd")]
        public HttpResponseMessage SkedUpdAsync(Sked Item)
        {
            StringContent parameter = core.Content<Sked>(Item);
            string command = core.getUrl("Sked/SkedUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("SkedCloneDay")]
        public HttpResponseMessage SkedCloneDayAsync(SkedCloneDay Item)
        {
            StringContent parameter = core.Content<SkedCloneDay>(Item);
            string command = core.getUrl("Sked/SkedCloneDay");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("SkedDel/{SkedID}/{SkedDate}")]
        public HttpResponseMessage SkedDelAsync(int SkedID, String SkedDate)
        {
            string command = core.getUrl($"Sked/SkedDel/{SkedID.ToString()}/{SkedDate}");
            return bridge.CallGet(command);
        }
    }
}
