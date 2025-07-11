using CallBridge;
using corespace;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.UI.WebControls.WebParts;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("UserCfg")]
    public class UserCfgController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("UserCfgGet/{UserCfgPageName}")]
        public HttpResponseMessage UserCfgGet(string UserCfgPageName)
        {
            try
            {
                return this.CallGet(core.getUrl($"UserCfg/UserCfgGet/{Global.GetCurrentUserID(this)}/{UserCfgPageName}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("UserCfgUpd")]
        public HttpResponseMessage UserCfgUpd(UserCfgUpdParam Item)
        {
            try
            {
                Item.UserID = Global.GetCurrentUserID(this);
                return this.CallPost(core.getUrl("UserCfg/UserCfgUpd"), core.Content<UserCfgUpdParam>(Item));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("UserCfgAllUpd")]
        public HttpResponseMessage UserCfgAllUpd(UserCfgAllUpdParam Item)
        {
            try
            {
                Item.UserID = Global.GetCurrentUserID(this);
                return this.CallPost(core.getUrl("UserCfg/UserCfgAllUpd"), core.Content<UserCfgAllUpdParam>(Item));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}