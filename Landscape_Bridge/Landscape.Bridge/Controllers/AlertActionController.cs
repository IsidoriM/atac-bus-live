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
            try
            {
                string command = core.getUrl($"AlertAction/AlertActionGet/{AlertActionID.ToString()}/{AlertActionAlertID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AlertActionUpd")]
        public HttpResponseMessage AlertActionUpdAsync(AlertAction Item)
        {
           

            try
            {
                StringContent parameter = core.Content<AlertAction>(Item);
                string command = core.getUrl("AlertAction/AlertActionUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AlertActionDel/{AlertActionID}")]
        public HttpResponseMessage AlertActionDelAsync(int AlertActionID)
        {
            try
            {
                string command = core.getUrl($"AlertAction/AlertActionDel/{AlertActionID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }


    }
}
