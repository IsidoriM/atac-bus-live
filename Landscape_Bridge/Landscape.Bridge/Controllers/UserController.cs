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
using CallBridge;
using corespace;
using System.Threading.Tasks;
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("User")]
    public class UserController : ApiController
    {
        public UserManager<IdentityUser> UserManager { get; private set; }
        public UserController() : this(Startup.UserManagerFactory())
        {

        }
        public UserController(UserManager<IdentityUser> userManager)
        {
            UserManager = userManager;
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("UserGet/{UserID}/{UserRoleID}/{Tenant}/{PageNumber}/{PageSize}/{Username}/{UserGivenName}/{UserSurname}")]
        public HttpResponseMessage UserGetAsync(int UserID, int UserRoleID, int Tenant, int PageNumber, int PageSize, String Username, String UserGivenName, String UserSurname)
        {
            int userID = Global.GetCurrentUserID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"User/UserGet/{UserID.ToString()}/{UserRoleID.ToString()}/{Tenant.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{Username}/{UserGivenName}/{UserSurname}/{TenantID.ToString()}/{userID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("UserUpd")]
        public HttpResponseMessage UserUpdAsync(User Item)
        {
            user acs = new user()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<user>(acs);
            string command = core.getUrl("User/UserUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("UserDel/{UserID}")]
        public HttpResponseMessage UserDelAsync(int UserID)
        {
            int userID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"User/UserDel/{UserID.ToString()}/{userID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("UserTelegramGet/{TelegramID}")]
        public HttpResponseMessage UserTelegramGetAsync(string TelegramID)
        {
            string command = core.getUrl($"User/UserTelegramGet/{TelegramID}");
            return bridge.CallGet(command);

        }
    }
}