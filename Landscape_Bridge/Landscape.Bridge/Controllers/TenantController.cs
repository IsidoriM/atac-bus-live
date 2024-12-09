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
    [RoutePrefix("Tenant")]
    public class TenantController : ApiController
    {
        [Authorize(Roles = "Admin, System, Operator, AcsOperator")]
        [HttpGet, Route("TenantGet/{TenantID}/{TenantName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage TenantGetAsync(int TenantID, string TenantName, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"Tenant/TenantGet/{TenantID.ToString()}/{TenantName}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator, AcsOperator")]
        [HttpGet, Route("TenantUserGet/{UserID}")]
        public HttpResponseMessage TenantUserGetAsync(int UserID)
        {
            string command = core.getUrl($"Tenant/TenantUserGet/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TenantImgGet/{TenantID}")]
        public HttpResponseMessage TenantImgGetAsync(int TenantID)
        {
            string command = core.getUrl($"Tenant/TenantImgGet/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TenantThumbGet/{TenantID}")]
        public HttpResponseMessage TenantThumbGetAsync(int TenantID)
        {
            string command = core.getUrl($"Tenant/TenantThumbGet/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("TenantUpd")]
        public HttpResponseMessage TenantUpdAsync(Tenant Item)
        {
            tenant acs = new tenant()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<tenant>(acs);
            string command = core.getUrl("Tenant/TenantUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("TenantDel/{TenantID}")]
        public HttpResponseMessage TenantDelAsync(int TenantID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int tenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"Tenant/TenantDel/{TenantID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{tenantID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}