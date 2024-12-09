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
    [RoutePrefix("AlertAction")]
    public class AlertActionController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AlertActionGet/{AlertActionID}/{AlertActionAlertID}")]
        public HttpResponseMessage AlertActionGetAsync(int AlertActionID, int AlertActionAlertID)
        {
            string command = core.getUrl($"AlertAction/AlertActionGet/{AlertActionID.ToString()}/{AlertActionAlertID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AlertActionUpd")]
        public HttpResponseMessage AlertActionUpdAsync(AlertAction Item)
        {
            StringContent parameter = core.Content<AlertAction>(Item);
            string command = core.getUrl("AlertAction/AlertActionUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AlertActionDel/{AlertActionID}")]
        public HttpResponseMessage AlertActionDelAsync(int AlertActionID)
        {
            string command = core.getUrl($"AlertAction/AlertActionDel/{AlertActionID.ToString()}");
            return bridge.CallGet(command);
        }


    }
}
