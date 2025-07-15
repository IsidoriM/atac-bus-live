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
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Alert")]
    public class AlertController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("AlertGet/{AlertID}/{AlertSiteID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AlertGetAsync(int AlertID, int AlertSiteID, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"Alert/AlertGet/{AlertID.ToString()}/{AlertSiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpPost, Route("AlertUpd")]
        public HttpResponseMessage AlertUpdAsync(Alert Item)
        {
            StringContent parameter = core.Content<Alert>(Item);
            string command = core.getUrl("Alert/AlertUpd");
            return this.CallPost(command, parameter);
        }

        [CustomAuthorize]
        [HttpGet, Route("AlertDel/{AlertID}")]
        public HttpResponseMessage AlertDelAsync(int AlertID)
        {
            string command = core.getUrl($"Alert/AlertDel/{AlertID.ToString()}");
            return this.CallGet(command);
        }


    }
}
