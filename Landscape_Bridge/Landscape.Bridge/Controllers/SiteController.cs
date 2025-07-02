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
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);

            if(Global.AllTenantsEnabled(this))
                UserID = -1;

            string command = core.getUrl($"Site/SiteGet/{SiteID}/{SiteName}/{ProvinceName}/{RegionName}/{OrderBy}/{PageNumber}/{PageSize}/{UserID}/{RoleID}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("SiteUserGet")]
        public HttpResponseMessage SiteUserGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Site/SiteUserGet/{UserID}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("SiteSubtypeGet")]
        public HttpResponseMessage SiteSubtypeGet()
        {
            string command = core.getUrl($"Site/SiteSubtypeGet");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("SiteTypeGet")]
        public HttpResponseMessage SiteTypeGet()
        {
            string command = core.getUrl($"Site/SiteTypeGet");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("RegionGet")]
        public HttpResponseMessage RegionGet()
        {
            string command = core.getUrl($"Site/RegionGet");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("SiteInfoGet/{SiteID}")]
        public HttpResponseMessage SiteInfoGet(int SiteID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Site/SiteInfoGet/{SiteID}/{UserID}/-1");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("SiteInfoByTenantGet/{SiteID}/{TenantID}")]
        public HttpResponseMessage SiteInfoByTenantGet(int SiteID, int TenantID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Site/SiteInfoGet/{SiteID}/{UserID}/{TenantID}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("SiteUpd")]
        public HttpResponseMessage SiteUpdAsync(Site Item)
        {
            site acs = new site()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this)
            };
            StringContent parameter = core.Content<site>(acs);
            string command = core.getUrl("Site/SiteUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("SitePositionUpd")]
        public HttpResponseMessage SitePositionUpdAsync(Site Item)
        {
            site acs = new site()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this)
            };
            StringContent parameter = core.Content<site>(acs);
            string command = core.getUrl("Site/SitePositionUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("SiteDel/{SiteID}")]
        public HttpResponseMessage SiteDelAsync(int SiteID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            string command = core.getUrl($"Site/SiteDel/{SiteID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("SiteTenantGet/{SiteID}")]
        public HttpResponseMessage SiteTenantGetAsync(int SiteID)
        {
            string command = core.getUrl($"Site/SiteTenantGet/{SiteID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("SiteFilterGet")]
        public HttpResponseMessage SiteFilterGet(SiteFilter param)
        {
            SiteFilterRequest request = new SiteFilterRequest()
            {
                Param = param,
                UserID = Global.GetCurrentUserID(this)
            };

            StringContent parameter = core.Content<SiteFilterRequest>(request);

            string command = core.getUrl("Site/SiteFilterGet");

            return bridge.CallPost(command, parameter);

        }
    }
}