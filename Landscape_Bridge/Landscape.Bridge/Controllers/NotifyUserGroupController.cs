using CallBridge;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyUserGroup")]
    public class NotifyUserGroupController : ApiController
    {
        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyUserGroupGet/{NotifyUserGroupID}/{NotifyUserID}/{NotifyGroupID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyUserGroupGetAsync(int NotifyUserGroupID, int NotifyUserID, int NotifyGroupID, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"NotifyUserGroup/NotifyUserGroupGet/{NotifyUserGroupID.ToString()}/{NotifyUserID.ToString()}/{NotifyGroupID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }
    }
}