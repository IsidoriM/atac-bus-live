using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Security;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity;
using System.Linq;
using corespace;
using CallBridge;
using DocumentFormat.OpenXml.Wordprocessing;
using static Landscape.Server.Const;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("User")]
    public class UserController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("UserGet/{UserID}/{UserRoleID}/{Tenant}/{PageNumber}/{PageSize}/{Username}/{UserGivenName}/{UserSurname}")]
        public HttpResponseMessage UserGet(int UserID, int UserRoleID, int Tenant, int PageNumber, int PageSize, String Username, String UserGivenName, String UserSurname)
        {
            try
            {
                return this.CallGet(core.getUrl($"User/UserGet/{UserID}/{UserRoleID}/{Tenant}/{PageNumber}/{PageSize}/{Username}/{UserGivenName}/{UserSurname}/{Global.GetCurrentUserID(this)}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("UserUpd")]
        public HttpResponseMessage UserUpd(User Item)
        {
            try
            {
                Item.CurrUserID = Global.GetCurrentUserID(this);
                Item.CurrRoleID = Global.GetCurrentRoleID(this);
                return this.CallPost(core.getUrl($"User/UserUpd"), core.Content<User>(Item));

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("UserDel/{UserID}")]
        public HttpResponseMessage UserDel(int UserID)
        {
            try
            {
                int CurrUserID = Global.GetCurrentUserID(this);
                int CurrRoleID = Global.GetCurrentRoleID(this);
                return this.CallGet(core.getUrl($"User/UserDel/{UserID}/{CurrUserID}/{CurrRoleID}"));

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("UserTelegramGet/{TelegramID}")]
        public HttpResponseMessage UserTelegramGet(string TelegramID)
        {
            try
            {
                return this.CallGet(core.getUrl($"User/UserTelegramGet/{TelegramID}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}