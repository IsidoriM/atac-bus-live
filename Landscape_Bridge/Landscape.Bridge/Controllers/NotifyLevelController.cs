using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyLevel")]
    public class NotifyLevelController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("NotifyLevelGet/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyLevelGetAsync(int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"NotifyLevel/NotifyLevelGet/{PageNumber}/{PageSize}/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("NotifyLevelInfoGet")]
        public HttpResponseMessage NotifyLevelInfoGetAsync()
        {
            try
            {
                string command = core.getUrl($"NotifyLevel/NotifyLevelInfoGet/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("NotifyLevelUpd")]
        public HttpResponseMessage NotifyLevelUpdAsync(NotifyLevelUpdParam Item)
        {
            try
            {
                notifyLevelUpdParam acs = new notifyLevelUpdParam()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };

                StringContent parameter = core.Content<notifyLevelUpdParam>(acs);
                string command = core.getUrl("NotifyLevel/NotifyLevelUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, Operator")]
        [CustomAuthorize]
        [HttpGet, Route("NotifyLevelDel/{NotifyLevelID}")]
        public HttpResponseMessage NotifyLevelDelAsync(int NotifyLevelID)
        {
            try
            {
                string command = core.getUrl($"NotifyLevel/NotifyLevelDel/{NotifyLevelID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}