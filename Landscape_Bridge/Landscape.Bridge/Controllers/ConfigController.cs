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
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Config")]
    public class ConfigController : ApiController
    {
        [Authorize(Roles = "Admin, System")]
        [HttpGet, Route("ConfigGet/{ConfigID}/{ConfigIDMin}/{ConfigIDMax}")]
        public HttpResponseMessage ConfigGetAsync(int ConfigID, int ConfigIDMin, int ConfigIDMax)
        {
            string command = core.getUrl($"Config/ConfigGet/{ConfigID.ToString()}/{ConfigIDMin.ToString()}/{ConfigIDMax.ToString()}");
            return this.CallGet(command);
        }

        [Authorize(Roles = "Admin, System")]
        [HttpGet, Route("ConfigGetByName/{ConfigName}")]
        public HttpResponseMessage ConfigGetByNameAsync(String ConfigName)
        {
            string command = core.getUrl($"Config/ConfigGetByName/{ConfigName}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpPost, Route("ConfigUpd")]
        public HttpResponseMessage ConfigUpdAsync(Config Item)
        {
            StringContent parameter = core.Content<Config>(Item);
            string command = core.getUrl("Config/ConfigUpd");
            return this.CallPost(command, parameter);
        }
    }
}