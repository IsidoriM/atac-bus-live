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
    [RoutePrefix("Alert")]
    public class AlertController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AlertGet/{AlertID}/{AlertSiteID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AlertGetAsync(int AlertID, int AlertSiteID, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"Alert/AlertGet/{AlertID.ToString()}/{AlertSiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AlertUpd")]
        public HttpResponseMessage AlertUpdAsync(Alert Item)
        {
            StringContent parameter = core.Content<Alert>(Item);
            string command = core.getUrl("Alert/AlertUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AlertDel/{AlertID}")]
        public HttpResponseMessage AlertDelAsync(int AlertID)
        {
            string command = core.getUrl($"Alert/AlertDel/{AlertID.ToString()}");
            return bridge.CallGet(command);
        }


    }
}
