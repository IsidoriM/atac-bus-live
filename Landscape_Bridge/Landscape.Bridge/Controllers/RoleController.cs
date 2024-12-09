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
    [RoutePrefix("Role")]
    public class RoleController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("RoleGet/{RoleID}")]
        public HttpResponseMessage RoleGetAsync(int RoleID)
        {
            string command = core.getUrl($"Role/RoleGet/{RoleID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("RoleUpd")]
        public HttpResponseMessage RoleUpdAsync(Role Item)
        {
            StringContent parameter = core.Content<Role>(Item);
            string command = core.getUrl("Role/RoleUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("RoleDel/{RoleID}")]
        public HttpResponseMessage RoleDelAsync(int RoleID)
        {
            string command = core.getUrl($"Role/RoleDel/{RoleID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}