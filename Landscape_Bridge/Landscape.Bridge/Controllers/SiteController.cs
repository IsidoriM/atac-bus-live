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
using Newtonsoft.Json;
using Landscape.DB.DML.PersonFilter;
using Landscape.DB.DML.SiteFilter;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Site")]
    public class SiteController : ApiController
    {
        [Authorize(Roles = "Admin, Operator, AcsOperator, ReadOnly, System, Technician")]
        [HttpGet, Route("SiteGet/{SiteID}/{SiteName}/{ProvinceName}/{RegionName}/{OrderBy}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage SiteGet(int SiteID, String SiteName, string ProvinceName, string RegionName, string OrderBy, int PageNumber, int PageSize)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);

                if (Global.AllTenantsEnabled(this))
                    UserID = -1;

                string command = core.getUrl($"Site/SiteGet/{SiteID}/{SiteName}/{ProvinceName}/{RegionName}/{OrderBy}/{PageNumber}/{PageSize}/{UserID}/{RoleID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("SiteUserGet")]
        public HttpResponseMessage SiteUserGetAsync()
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Site/SiteUserGet/{UserID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("SiteSubtypeGet")]
        public HttpResponseMessage SiteSubtypeGet()
        {
            try
            {
                string command = core.getUrl($"Site/SiteSubtypeGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("SiteTypeGet")]
        public HttpResponseMessage SiteTypeGet()
        {
            try
            {
                string command = core.getUrl($"Site/SiteTypeGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("RegionGet")]
        public HttpResponseMessage RegionGet()
        {
            try
            {
                string command = core.getUrl($"Site/RegionGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("SiteInfoGet/{SiteID}")]
        public HttpResponseMessage SiteInfoGet(int SiteID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Site/SiteInfoGet/{SiteID}/{UserID}/-1");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("SiteInfoByTenantGet/{SiteID}/{TenantID}")]
        public HttpResponseMessage SiteInfoByTenantGet(int SiteID, int TenantID)
        {
           
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Site/SiteInfoGet/{SiteID}/{UserID}/{TenantID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("SiteUpd")]
        public HttpResponseMessage SiteUpdAsync(Site Item)
        {
            

            try
            {
                site acs = new site()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<site>(acs);
                string command = core.getUrl("Site/SiteUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("SitePositionUpd")]
        public HttpResponseMessage SitePositionUpdAsync(Site Item)
        {
            

            try
            {
                site acs = new site()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<site>(acs);
                string command = core.getUrl("Site/SitePositionUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("SiteDel/{SiteID}")]
        public HttpResponseMessage SiteDelAsync(int SiteID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"Site/SiteDel/{SiteID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("SiteTenantGet/{SiteID}")]
        public HttpResponseMessage SiteTenantGetAsync(int SiteID)
        {
            try
            {
                string command = core.getUrl($"Site/SiteTenantGet/{SiteID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("SiteFilterGet")]
        public HttpResponseMessage SiteFilterGet(SiteFilter param)
        {
            try
            {
                SiteFilterRequest request = new SiteFilterRequest()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<SiteFilterRequest>(request);

                string command = core.getUrl("Site/SiteFilterGet");

                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            

        }
    }
}