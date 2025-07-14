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
        [CustomAuthorize]
        [HttpPost, Route("SkedUpd")]
        public HttpResponseMessage SkedUpdAsync(Sked Item)
        {
            StringContent parameter = core.Content<Sked>(Item);
            string command = core.getUrl("Sked/SkedUpd");
            return this.CallPost(command, parameter);
        }

        [CustomAuthorize]
        [HttpPost, Route("SkedCloneDay")]
        public HttpResponseMessage SkedCloneDayAsync(SkedCloneDay Item)
        {
            StringContent parameter = core.Content<SkedCloneDay>(Item);
            string command = core.getUrl("Sked/SkedCloneDay");
            return this.CallPost(command, parameter);
        }

        [CustomAuthorize]
        [HttpGet, Route("SkedDel/{SkedID}/{SkedDate}")]
        public HttpResponseMessage SkedDelAsync(int SkedID, String SkedDate)
        {
            string command = core.getUrl($"Sked/SkedDel/{SkedID.ToString()}/{SkedDate}");
            return this.CallGet(command);
        }
    }
}
