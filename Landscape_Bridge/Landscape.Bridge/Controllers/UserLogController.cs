using System;
using System.Web;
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
    [RoutePrefix("UserLog")]
    public class UserLogController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("UserLogGet")]
        public HttpResponseMessage UserLogGetAsync(UserLogGetParam Params)
        {
            StringContent parameter = core.Content<UserLogGetParam>(Params);
            string command = core.getUrl("UserLog/UserLogGet");
            return bridge.CallPost(command, parameter);
        }
    }
}