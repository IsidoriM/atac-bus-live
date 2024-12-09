using CallBridge;
using CallingClasses;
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
    [RoutePrefix("NotifyTime")]
    public class NotifyTimeController : ApiController
    {
        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyTimeGet/{NotifyTimeID}/{NotifyTimeName}/{NotifyTimeHourStart}/{NotifyTimeHourEnd}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyTimeGetAsync(int NotifyTimeID, string NotifyTimeName, string NotifyTimeHourStart, string NotifyTimeHourEnd,
            int PageNumber, int PageSize)
        {
            string command = core.getUrl($"NotifyTime/NotifyTimeGet/{NotifyTimeID.ToString()}/{NotifyTimeName}/{NotifyTimeHourStart}/{NotifyTimeHourEnd}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("NotifyTimeUpd")]
        public HttpResponseMessage NotifyTimeUpdAsync(NotifyTime Item)
        {
            notifyTime acs = new notifyTime()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<notifyTime>(acs);
            string command = core.getUrl("NotifyTime/NotifyTimeUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyTimeDel/{NotifyTimeID}")]
        public HttpResponseMessage NotifyTimeDelAsync(int NotifyTimeID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"NotifyTime/NotifyTimeDel/{NotifyTimeID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}
