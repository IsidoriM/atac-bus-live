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
    [RoutePrefix("Theme")]
    public class ThemeController : ApiController
    {
        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("ThemeGet")]
        public HttpResponseMessage ThemeGetAsync()
        {
            string command = core.getUrl($"Theme/ThemeGet");
            return bridge.CallGet(command);
        }
    }
}