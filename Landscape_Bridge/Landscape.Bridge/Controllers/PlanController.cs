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
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Plan")]
    public class PlanController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PlanGet/{PlanID}/{SiteID}/{PageNumber}/{PageSize}/{PlanName}/{SiteName}")]
        public HttpResponseMessage PlanGetAsync(int PlanID, int SiteID, int PageNumber, int PageSize, String PlanName, String SiteName)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Plan/PlanGet/{PlanID.ToString()}/{SiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{PlanName}/{SiteName}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PlanImgGet/{PlanID}/{SiteID}")]
        public HttpResponseMessage PlanImgGetAsync(int PlanID, int SiteID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Plan/PlanImgGet/{PlanID.ToString()}/{SiteID.ToString()}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PlanThumbGet/{PlanID}/{SiteID}")]
        public HttpResponseMessage PlanThumbGetAsync(int PlanID, int SiteID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Plan/PlanThumbGet/{PlanID.ToString()}/{SiteID.ToString()}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("PlanUpd")]
        public HttpResponseMessage PlanUpdAsync(Plan Item)
        {
            plan acs = new plan()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<plan>(acs);
            string command = core.getUrl("Plan/PlanUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("PlanDel/{PlanID}")]
        public HttpResponseMessage PlanDelAsync(int PlanID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"Plan/PlanDel/{PlanID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}