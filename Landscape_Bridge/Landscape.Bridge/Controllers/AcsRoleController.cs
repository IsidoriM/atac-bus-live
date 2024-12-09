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
    [RoutePrefix("AcsRole")]
    public class AcsRoleController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsRoleGet/{AcsRoleID}/{AcsRoleName}/{AcsRoleDescription}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsRoleGetAsync(int AcsRoleID, string AcsRoleName, string AcsRoleDescription, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"AcsRole/AcsRoleGet/{AcsRoleID.ToString()}/{AcsRoleName}/{AcsRoleDescription}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsRoleUpd")]
        public HttpResponseMessage AcsRoleUpdAsync(AcsRole Item)
        {
            StringContent parameter = core.Content<AcsRole>(Item);
            string command = core.getUrl("AcsRole/AcsRoleUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsRoleDel/{AcsRoleID}")]
        public HttpResponseMessage AcsRoleDelAsync(int AcsRoleID)
        {
            string command = core.getUrl($"AcsRole/AcsRoleDel/{AcsRoleID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}