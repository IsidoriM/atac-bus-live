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
    [RoutePrefix("AlertAction")]
    public class AlertActionController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("AlertActionGet/{AlertActionID}/{AlertActionAlertID}")]
        public HttpResponseMessage AlertActionGetAsync(int AlertActionID, int AlertActionAlertID)
        {
            string command = core.getUrl($"AlertAction/AlertActionGet/{AlertActionID.ToString()}/{AlertActionAlertID.ToString()}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpPost, Route("AlertActionUpd")]
        public HttpResponseMessage AlertActionUpdAsync(AlertAction Item)
        {
            StringContent parameter = core.Content<AlertAction>(Item);
            string command = core.getUrl("AlertAction/AlertActionUpd");
            return this.CallPost(command, parameter);
        }

        [CustomAuthorize]
        [HttpGet, Route("AlertActionDel/{AlertActionID}")]
        public HttpResponseMessage AlertActionDelAsync(int AlertActionID)
        {
            string command = core.getUrl($"AlertAction/AlertActionDel/{AlertActionID.ToString()}");
            return this.CallGet(command);
        }


    }
}
