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
    [RoutePrefix("NotifylevelGroup")]
    public class NotifyLevelGroupController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("NotifyLevelGroupGet/{NotifyLevelID}")]
        public HttpResponseMessage NotifyLevelGroupGetAsync(int NotifyLevelID)
        {
            try
            {
                string command = core.getUrl($"NotifylevelGroup/NotifyLevelGroupGet/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}