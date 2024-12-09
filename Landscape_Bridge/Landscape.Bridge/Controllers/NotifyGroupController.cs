using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using System.Linq;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyGroup")]
    public class NotifyGroupController : ApiController
    {
        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyGroupGet/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyGroupGetAsync(int PageNumber, int PageSize)
        {
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"NotifyGroup/NotifyGroupGet/{PageNumber.ToString()}/{PageSize.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyLevelGroupGet/{NotifyLevelID}")]
        public HttpResponseMessage NotifyLevelGroupGetAsync(int NotifyLevelID)
        {
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"NotifyGroup/NotifyLevelGroupGet/{NotifyLevelID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("NotifyGroupUpd")]
        public HttpResponseMessage NotifyGroupUpdAsync(NotifyGroup_ALL Item)
        {
            notifyGroup_ALL acs = new notifyGroup_ALL()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<notifyGroup_ALL>(acs);
            string command = core.getUrl("NotifyGroup/NotifyGroupUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyGroupDel/{NotifyGroupID}")]
        public HttpResponseMessage NotifyGroupDelAsync(int NotifyGroupID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"NotifyGroup/NotifyGroupDel/{NotifyGroupID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);

        }


    }
}