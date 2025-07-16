using CallBridge;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyUserGroup")]
    public class NotifyUserGroupController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("NotifyUserGroupGet/{NotifyUserGroupID}/{NotifyUserID}/{NotifyGroupID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyUserGroupGetAsync(int NotifyUserGroupID, int NotifyUserID, int NotifyGroupID, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"NotifyUserGroup/NotifyUserGroupGet/{NotifyUserGroupID.ToString()}/{NotifyUserID.ToString()}/{NotifyGroupID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


          
        }
    }
}