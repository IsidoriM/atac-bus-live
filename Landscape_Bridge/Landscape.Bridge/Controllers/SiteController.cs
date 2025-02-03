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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Site")]
    public class SiteController : ApiController
    {
        [Authorize(Roles = "Admin, Operator, AcsOperator, ReadOnly, System, Technician")]
        [HttpGet, Route("SiteGet/{SiteID}/{PageNumber}/{PageSize}/{SiteName}")]
        public HttpResponseMessage SiteGetAsync(int SiteID, int PageNumber, int PageSize, String SiteName)
        {
            int UserID = Global.GetCurrentUserID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"Site/SiteGet/{SiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{SiteName}/{UserID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("SiteUserGet")]
        public HttpResponseMessage SiteUserGetAsync()
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Site/SiteUserGet/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("SiteInfoGet/{SiteID}")]
        public HttpResponseMessage SiteInfoGetAsync(int SiteID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"Site/SiteInfoGet/{SiteID.ToString()}/{UserID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
            //HttpResponseMessage response = bridge.CallGet(command);
            //if (response != null)
            //{
            //    var _response = response.Content.ReadAsStringAsync();

            //    if (response.StatusCode.Equals(HttpStatusCode.OK))
            //    {
            //        var generatedcsResponce = JsonConvert.DeserializeObject<List<datiSite>>(_response.Result);
            //        return Request.CreateResponse(HttpStatusCode.OK, generatedcsResponce);
            //    }
            //}
            //return response;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("SiteUpd")]
        public HttpResponseMessage SiteUpdAsync(Site Item)
        {
            site acs = new site()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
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
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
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
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"Site/SiteDel/{SiteID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("SiteTenantGet/{SiteID}")]
        public HttpResponseMessage SiteTenantGetAsync(int SiteID)
        {
            string command = core.getUrl($"Site/SiteTenantGet/{SiteID.ToString()}");
            return bridge.CallGet(command);
        }
    }

    //public class datiSite
    //{
    //    public int SiteID { get; set; }
    //    public string SiteName { get; set; }
    //    public string SiteDescr { get; set; }
    //    public decimal SiteLatitude { get; set; }
    //    public decimal SiteLongitude { get; set; }
    //    public int SiteImgIconID { get; set; }
    //    public int Areas { get; set; }
    //    public int Devices { get; set; }
    //    public int Sensors { get; set; }
    //    public int PMLs { get; set; }
    //    public int Alarms { get; set; }
    //    public int MultiAttribStatePriorityID { get; set; }
    //    public string StatePriorityColorBg { get; set; }
    //}
}