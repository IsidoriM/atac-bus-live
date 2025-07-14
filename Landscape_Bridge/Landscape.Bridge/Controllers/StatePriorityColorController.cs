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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("StatePriorityColor")]
    public class StatePriorityColorController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("StatePriorityColorGet/{StatePriorityColorID}/{PageNumber}/{PageSize}/{StatePriorityName}")]
        public HttpResponseMessage StatePriorityColorGetAsync(int StatePriorityColorID, int PageNumber, int PageSize, String StatePriorityName)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"StatePriorityColor/StatePriorityColorGet/{StatePriorityColorID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{StatePriorityName}/{UserID.ToString()}");
                return this.CallGet(command);

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("StatePriorityColorUpd")]
        public HttpResponseMessage StatePriorityColorUpdAsync(StatePriorityColor Item)
        {
            try
            {
                StringContent parameter = core.Content<StatePriorityColor>(Item);
                string command = core.getUrl("StatePriorityColor/StatePriorityColorUpd");
                return this.CallPost(command, parameter);

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("StatePriorityColorDel/{StatePriorityColorID}")]
        public HttpResponseMessage StatePriorityColorDelAsync(int StatePriorityColorID)
        {
            try
            {
                string command = core.getUrl($"StatePriorityColorStatePriorityColorDel/{StatePriorityColorID.ToString()}");
                return this.CallGet(command);

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}