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
using CallingClasses;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("StatValue")]
    public class StatValueController : ApiController
    {
        static Object l = new object();

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly")]
        [HttpPost, Route("StatValueGet")]
        public HttpResponseMessage StatValueGetAsync(StatValueParam Params)
        {
            try
            {
                statValueParam acs = new statValueParam()
                {
                    item = Params,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };

                StringContent parameter = core.Content<statValueParam>(acs);
                string command = core.getUrl("StatValue/StatValueGet");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}