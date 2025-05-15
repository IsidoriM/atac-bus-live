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
            return bridge.CallGet(core.getUrl($"UserCfg/UserCfgGet/{Global.GetCurrentUserID(this)}/{UserCfgPageName}"));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("UserCfgUpd")]
        public HttpResponseMessage UserCfgUpd(UserCfgUpdParam Item)
        {
            Item.UserID = Global.GetCurrentUserID(this);
            return bridge.CallPost(core.getUrl("UserCfg/UserCfgUpd"), core.Content<UserCfgUpdParam>(Item));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("UserCfgAllUpd")]
        public HttpResponseMessage UserCfgAllUpd(UserCfgAllUpdParam Item)
        {
            Item.UserID = Global.GetCurrentUserID(this);
            return bridge.CallPost(core.getUrl("UserCfg/UserCfgAllUpd"), core.Content<UserCfgAllUpdParam>(Item));
        }
    }
}