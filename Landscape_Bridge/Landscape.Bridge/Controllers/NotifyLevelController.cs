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
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyLevel")]
    public class NotifyLevelController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("NotifyLevelGet/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyLevelGetAsync(int PageNumber, int PageSize)
        {
            string command = core.getUrl($"NotifyLevel/NotifyLevelGet/{PageNumber}/{PageSize}/{Global.GetCurrentUserID(this)}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("NotifyLevelInfoGet")]
        public HttpResponseMessage NotifyLevelInfoGetAsync()
        {
            string command = core.getUrl($"NotifyLevel/NotifyLevelInfoGet/{Global.GetCurrentUserID(this)}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("NotifyLevelUpd")]
        public HttpResponseMessage NotifyLevelUpdAsync(NotifyLevelUpdParam Item)
        {
            notifyLevelUpdParam acs = new notifyLevelUpdParam()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this)
            };

            StringContent parameter = core.Content<notifyLevelUpdParam>(acs);
            string command = core.getUrl("NotifyLevel/NotifyLevelUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyLevelDel/{NotifyLevelID}")]
        public HttpResponseMessage NotifyLevelDelAsync(int NotifyLevelID)
        {
            string command = core.getUrl($"NotifyLevel/NotifyLevelDel/{NotifyLevelID}");
            return bridge.CallGet(command);
        }
    }
}