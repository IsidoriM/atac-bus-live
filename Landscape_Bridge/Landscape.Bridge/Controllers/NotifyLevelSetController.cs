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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyLevelSet")]
    public class NotifyLevelSetController : ApiController
    {
        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyLevelSetGet/{NotifyLevelSetID}/{DeviceID}/{SiteID}/{LocationID}/{PageNumber}/{PageSize}/{DeviceName}/{MultiAttribName}")]
        public HttpResponseMessage NotifyLevelSetGetAsync(int NotifyLevelSetID, int DeviceID, int SiteID, int LocationID, int PageNumber, int PageSize, String DeviceName, String MultiAttribName)
        {
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"NotifyLevelSet/NotifyLevelSetGet/{NotifyLevelSetID.ToString()}/{DeviceID.ToString()}/{SiteID.ToString()}/{LocationID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceName}/{MultiAttribName}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("NotifyEdgeDeviceGet")]
        public HttpResponseMessage NotifyEdgeDeviceGetAsync()
        {
            string command = core.getUrl($"NotifyLevelSet/NotifyEdgeDeviceGet");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("NotifyEdgeUsersGet/{NotifyGroupID}")]
        public HttpResponseMessage NotifyEdgeUsersGetAsync(int NotifyGroupID)
        {
            string command = core.getUrl($"NotifyLevelSet/NotifyEdgeUsersGet/{NotifyGroupID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("NotifyLevelSetUpd")]
        public HttpResponseMessage NotifyLevelSetUpdAsync(NotifyLevelSet Item)
        {
            StringContent parameter = core.Content<NotifyLevelSet>(Item);
            string command = core.getUrl("NotifyLevelSet/NotifyLevelSetUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("NotifyLevelSetChk")]
        public HttpResponseMessage NotifyLevelSetChkAsync(NotifyLevelSet Item)
        {
            StringContent parameter = core.Content<NotifyLevelSet>(Item);
            string command = core.getUrl("NotifyLevelSet/NotifyLevelSetChk");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyLevelSetDel/{NotifyLevelSetID}")]
        public HttpResponseMessage NotifyLevelSetDelAsync(int NotifyLevelSetID)
        {
            string command = core.getUrl($"NotifyLevelSet/NotifyLevelSetDel/{NotifyLevelSetID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyLevelSetFill/{DefaultLevelID}")]
        public HttpResponseMessage NotifyLevelSetFillAsync(int DefaultLevelID)
        {
            string command = core.getUrl($"NotifyLevelSet/NotifyLevelSetFill/{DefaultLevelID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}