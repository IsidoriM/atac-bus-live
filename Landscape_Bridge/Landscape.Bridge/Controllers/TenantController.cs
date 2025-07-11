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
            try
            {
                string command = core.getUrl($"Tenant/TenantGet/{TenantID.ToString()}/{TenantName}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator, AcsOperator")]
        [HttpGet, Route("TenantUserGet/{UserID}")]
        public HttpResponseMessage TenantUserGetAsync(int UserID)
        {
            try
            {
                string command = core.getUrl($"Tenant/TenantUserGet/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TenantImgGet/{TenantID}")]
        public HttpResponseMessage TenantImgGetAsync(int TenantID)
        {
            try
            {
                string command = core.getUrl($"Tenant/TenantImgGet/{TenantID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TenantThumbGet/{TenantID}")]
        public HttpResponseMessage TenantThumbGetAsync(int TenantID)
        {
            try
            {
                string command = core.getUrl($"Tenant/TenantThumbGet/{TenantID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("TenantUpd")]
        public HttpResponseMessage TenantUpdAsync(Tenant Item)
        {
            try
            {
                tenant acs = new tenant()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<tenant>(acs);
                string command = core.getUrl("Tenant/TenantUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("TenantDel/{TenantID}")]
        public HttpResponseMessage TenantDelAsync(int TenantID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"Tenant/TenantDel/{TenantID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}