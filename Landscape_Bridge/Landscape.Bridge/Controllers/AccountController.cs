using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OAuth;
using Landscape.Server.Models;
using Landscape.Server.Providers;
using Landscape.Server.Results;
using System.Security.Principal;
using System.Threading;
using System.Security;
using System.Web.SessionState;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.ActiveDirectory.Lib.Services;
using static Landscape.Server.Const;
using Microsoft.AspNet.Identity.Owin;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Account")]
    public class AccountController : ApiController
    {
        private const string LocalLoginProvider = "Locale";

        public AccountController()
            : this(Startup.UserManagerFactory(), Startup.OAuthOptions.AccessTokenFormat)
        {
        }

        public AccountController(UserManager<IdentityUser> userManager,
            ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
        {
            UserManager = userManager;
            AccessTokenFormat = accessTokenFormat;
        }

        public UserManager<IdentityUser> UserManager { get; private set; }
        public RoleManager<IdentityRole> RoleManager { get; private set; }
        public ISecureDataFormat<AuthenticationTicket> AccessTokenFormat { get; private set; }

        private int GetUserRole()
        {
            if (Thread.CurrentPrincipal.IsInRole("Admin")) return 1;
            if (Thread.CurrentPrincipal.IsInRole("Operator")) return 2;
            if (Thread.CurrentPrincipal.IsInRole("ReadOnly")) return 3;
            if (Thread.CurrentPrincipal.IsInRole("System")) return 4;
            if (Thread.CurrentPrincipal.IsInRole("Technician")) return 5;
            if (Thread.CurrentPrincipal.IsInRole("AcsOperator")) return 6;
            if (Thread.CurrentPrincipal.IsInRole("NotifyOnly")) return 7;
            return -1;
        }

        [Authorize]
     //   [HostAuthentication(DefaultAuthenticationTypes.ExternalBearer)]
        [Route("UserInfo")]
        public UserInfoViewModel GetUserInfo()
        {
            Tenant defaultTenant;
            List<Tenant> userTenants;
            ExternalLoginData externalLogin = ExternalLoginData.FromIdentity(User.Identity as ClaimsIdentity);
            int UserRoleID = GetUserRole();

            User_BLL user_bll = new User_BLL();
            User user = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, User.Identity.Name, null, null)[0];
            user_bll.CloseConnection();

            Tenant_BLL tenant_bll = new Tenant_BLL();
            userTenants = tenant_bll.TenantGet(user.UserID, 0, null, 0, 0);

            defaultTenant = userTenants.FirstOrDefault(_ => _.TenantID == user.UserTenantID);

            return new UserInfoViewModel
            {
                UserID = Global.GetCurrentUserID(this),
                UserName = user.UserName,
                HasRegistered = externalLogin == null,
                LoginProvider = externalLogin != null ? externalLogin.LoginProvider : null,
                RoleID = UserRoleID,
                CommandsEnabled = ((UserRoleID == (int)Const.UserRoles.Admin || UserRoleID == (int)Const.UserRoles.Operator || UserRoleID == (int)Const.UserRoles.AcsOperator)) ||
                                    (UserRoleID == (int)Const.UserRoles.ReadOnly && Global.EnableReadOnlyRoleCommands),
                MaskPrivacy = user.UserMaskPrivacy,
                PwdChangeRequired = user.UserPwdChangeRequired,
                TenantID = user.UserTenantID,
                Tenants = userTenants,
                VrReception = user.UserVirtualReception
            };
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("SetCurrentTenant/{TenantID}")]
        public HttpResponseMessage SetCurrentTenant(int TenantID)
        {
            try
            {
                Global.SetCurrentTenantID(this, TenantID);
                return Request.CreateResponse(HttpStatusCode.OK, TenantID);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AccountController.SetCurrentTenant: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [AllowAnonymous]
        [Route("Login")]
        public async Task<IHttpActionResult> Login(LoginViewModel model)
        {
            try
            {
                ClaimsIdentity oAuthIdentity, cookieIdentity;
                IdentityUser user = null;
                //RDD Active Directory
                var useAd = Global.EnableLoginActiveDirectory;
                //var useAd = false;
                if (useAd)
                {
                    Config_BLL config_bll = new Config_BLL();
                    Config config = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY")[0];
                    Config configGroupsSAdmin = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY_GROUPS_SADMIN")[0];
                    Config configGroupsAdmin = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY_GROUPS_ADMIN")[0];
                    Config configGroupsOperator = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY_GROUPS_OPERATOR")[0];
                    Config configDefTenant = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY_GROUPS_DEF_TENANT")[0];
                    config_bll.CloseConnection();

                    var configService = new ActiveDirectoryConfigService(
                        domain: config.ConfigValue1,
                        node: config.ConfigValue2,
                        userName: config.ConfigValue3,
                        password: config.ConfigValue4,
                        impersonale: false
                        //domain: "172.18.0.52",
                        //node: "LDAP://172.18.0.52/CN=Users,DC=herasviluppo,DC=local",
                        //userName: "administrator",
                        //password: "Segreta2014",
                        //impersonale: false
                        );
                    var userService = new UserService(configService);
                    if (userService.ValidateCredentials(model.UserName, model.Password))
                    {
                        GroupService gs = new GroupService(configService);
                        if (gs.GetUserGroups(model.UserName).FirstOrDefault(x => x == configGroupsSAdmin.ConfigValue1) != null)
                        {
                            user = await UserManager.FindByNameAsync(model.UserName);
                            if (user == null)
                            {
                                var uN = userService.GetUserADProp(model.UserName);
                                //uN = new UserService.UserADProp()
                                //{
                                //    GivenName = "testDanieleee",
                                //    Surname = "cognome",
                                //    EmailAddress = "1@1.it"
                                //};
                                IdentityUser NewUser;
                                IdentityResult CreateResult;
                                IdentityResult AddRoleResult;
                                bool PwdChangeRequiredEnabled = false;
                                Role_BLL role_bll = new Role_BLL();
                                var role = role_bll.RoleGet((int)UserRoles.Admin)[0];
                                RegisterBindingModel reg = new RegisterBindingModel()
                                {
                                    UserName = model.UserName,
                                    RoleID = role.RoleID.Value,
                                    RoleName = "Admin",
                                    //RoleName = role.RoleName,
                                    GivenName = uN.GivenName,
                                    Surname = uN.Surname,
                                    UserEmail = uN.EmailAddress
                                };
                                NewUser = new IdentityUser { UserName = reg.UserName };
                                CreateResult = await UserManager.CreateAsync(NewUser);
                                AddRoleResult = UserManager.AddToRole(NewUser.Id, reg.RoleName);
                                User userAD = new User();
                                //user.UserGivenName = model.GivenName;
                                //user.UserSurname = model.Surname;
                                userAD.UserName = reg.UserName;
                                userAD.UserAspNetID = NewUser.Id;
                                userAD.UserRoleID = reg.RoleID;
                                userAD.UserGivenName = reg.GivenName;
                                userAD.UserSurname = reg.Surname;
                                userAD.UserEmail = reg.UserEmail;
                                userAD.UserTenantID = Global.DefaultTenantIdSuperAdminActiveDirectory;
                                userAD.AuthType = "AD";

                                User_BLL user_bll = new User_BLL();
                                int UserID = user_bll.UserUpd(-1, userAD, ref PwdChangeRequiredEnabled);
                                user_bll.CloseConnection();

                                if (UserID == 0)
                                {
                                    //return Unauthorized();
                                }
                                else
                                {
                                    user = await UserManager.FindByNameAsync(model.UserName);
                                }

                            }
                        }
                        else if (gs.GetUserGroups(model.UserName).FirstOrDefault(x => x == configGroupsAdmin.ConfigValue1) != null)
                        {
                            user = await UserManager.FindByNameAsync(model.UserName);
                            if (user == null)
                            {
                                var uN = userService.GetUserADProp(model.UserName);
                                IdentityUser NewUser;
                                IdentityResult CreateResult;
                                IdentityResult AddRoleResult;
                                bool PwdChangeRequiredEnabled = false;
                                Role_BLL role_bll = new Role_BLL();
                                var role = role_bll.RoleGet((int)UserRoles.Admin)[0];
                                RegisterBindingModel reg = new RegisterBindingModel()
                                {
                                    UserName = model.UserName,
                                    RoleID = role.RoleID.Value,
                                    RoleName = "Operator",
                                    GivenName = uN.GivenName,
                                    Surname = uN.Surname,
                                    UserEmail = uN.EmailAddress
                                };
                                NewUser = new IdentityUser { UserName = reg.UserName };
                                CreateResult = await UserManager.CreateAsync(NewUser);
                                AddRoleResult = UserManager.AddToRole(NewUser.Id, reg.RoleName);
                                User userAD = new User();
                                userAD.UserName = reg.UserName;
                                userAD.UserAspNetID = NewUser.Id;
                                userAD.UserRoleID = reg.RoleID;
                                userAD.UserGivenName = reg.GivenName;
                                userAD.UserSurname = reg.Surname;
                                userAD.UserEmail = reg.UserEmail;
                                userAD.UserTenantID = Convert.ToInt32(configGroupsSAdmin.ConfigValue1);
                                userAD.AuthType = "AD";

                                User_BLL user_bll = new User_BLL();
                                int UserID = user_bll.UserUpd(-1, userAD, ref PwdChangeRequiredEnabled);
                                user_bll.CloseConnection();

                                if (UserID == 0)
                                {
                                    //return Unauthorized();
                                }
                                else
                                {
                                    user = await UserManager.FindByNameAsync(model.UserName);
                                }

                            }
                        }
                        else if (gs.GetUserGroups(model.UserName).FirstOrDefault(x => x == configGroupsOperator.ConfigValue1) != null)
                        {
                            user = await UserManager.FindByNameAsync(model.UserName);
                            if (user == null)
                            {
                                var uN = userService.GetUserADProp(model.UserName);
                                IdentityUser NewUser;
                                IdentityResult CreateResult;
                                IdentityResult AddRoleResult;
                                bool PwdChangeRequiredEnabled = false;
                                Role_BLL role_bll = new Role_BLL();
                                var role = role_bll.RoleGet((int)UserRoles.AcsOperator)[0];
                                RegisterBindingModel reg = new RegisterBindingModel()
                                {
                                    UserName = model.UserName,
                                    RoleID = role.RoleID.Value,
                                    RoleName = "AcsOperator",
                                    GivenName = uN.GivenName,
                                    Surname = uN.Surname,
                                    UserEmail = uN.EmailAddress
                                };
                                NewUser = new IdentityUser { UserName = reg.UserName };
                                CreateResult = await UserManager.CreateAsync(NewUser);
                                AddRoleResult = UserManager.AddToRole(NewUser.Id, reg.RoleName);
                                User userAD = new User();
                                userAD.UserName = reg.UserName;
                                userAD.UserAspNetID = NewUser.Id;
                                userAD.UserRoleID = reg.RoleID;
                                userAD.UserGivenName = reg.GivenName;
                                userAD.UserSurname = reg.Surname;
                                userAD.UserEmail = reg.UserEmail;
                                userAD.UserTenantID = Convert.ToInt32(configGroupsSAdmin.ConfigValue1);
                                userAD.AuthType = "AD";

                                User_BLL user_bll = new User_BLL();
                                int UserID = user_bll.UserUpd(-1, userAD, ref PwdChangeRequiredEnabled);
                                user_bll.CloseConnection();

                                if (UserID == 0)
                                {
                                    //return Unauthorized();
                                }
                                else
                                {
                                    user = await UserManager.FindByNameAsync(model.UserName);
                                }

                            }
                        }
                        else
                        {
                            user = await UserManager.FindAsync(model.UserName, model.Password);
                            //if (user == null)
                            //    return Unauthorized();
                        }
                    }
                    else
                    {
                        user = await UserManager.FindAsync(model.UserName, model.Password);
                        //if (user == null)
                        //    return Unauthorized();
                    }
                }
                else
                {
                    user = await UserManager.FindAsync(model.UserName, model.Password);

                    if (user != null)
                    {
                        User_BLL user_bll = new User_BLL();
                        User OneUser = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, model.UserName, null, null)[0];
                        if (OneUser.UserExpireDate.HasValue && DateTime.Today > OneUser.UserExpireDate.Value) {
                            return Unauthorized();
                        }
                    }

                }
                //user = await UserManager.FindAsync(model.UserName, model.Password);
                //RDD Active Directory fine
                ExternalLoginData externalLogin = ExternalLoginData.FromIdentity(User.Identity as ClaimsIdentity);

                bool hasRegistered = user != null;
                int userID = -1;
                string userName = "";
                int userRoleID = -1;
                int userTenantID = -1;

                if (hasRegistered)
                {
                    Authentication.SignOut(DefaultAuthenticationTypes.ExternalCookie);

                    oAuthIdentity = await UserManager.CreateIdentityAsync(user, OAuthDefaults.AuthenticationType);
                    cookieIdentity = await UserManager.CreateIdentityAsync(user, CookieAuthenticationDefaults.AuthenticationType);

                    User_BLL user_bll = new User_BLL();
                    User OneUser = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, model.UserName, null, null)[0];

                    oAuthIdentity.Label = OneUser.UserID.ToString();
                    cookieIdentity.Label = OneUser.UserID.ToString();
                    cookieIdentity.AddClaim(new Claim("OneUserID", OneUser.UserID.ToString()));
                    cookieIdentity.AddClaim(new Claim("OneRoleID", OneUser.UserRoleID.ToString()));
                    cookieIdentity.AddClaim(new Claim("OneCurrentTenantID", OneUser.UserTenantID.ToString()));

                    userID = OneUser.UserID;
                    userName = OneUser.UserName;
                    userRoleID = OneUser.UserRoleID;
                    userTenantID = OneUser.UserTenantID;

                    AuthenticationProperties properties = ApplicationOAuthProvider.CreateProperties(user.UserName);
                    Authentication.SignIn(properties, oAuthIdentity, cookieIdentity);

                    System.Threading.Thread.CurrentPrincipal = new GenericPrincipal(
                                                                    new GenericIdentity(OneUser.UserID.ToString()),
                                                                    new string[] { }
                                                                    );
                }
                else
                {
                    return Unauthorized();
                }
                LoggerOperator.StaticLog(LoggerOperator.Crud.LOGIN, LoggerOperator.Entity.USER, userID.ToString(), user.UserName, null, null, userID, userRoleID, userTenantID);
                return Ok();
            }
            catch (Exception e)
            {
                return Unauthorized();
            }

        }

        [Route("Logout")]
        public IHttpActionResult Logout()
        {
            Authentication.SignOut(CookieAuthenticationDefaults.AuthenticationType);
            return Ok();
        }

        [Route("ManageInfo")]
        public async Task<ManageInfoViewModel> GetManageInfo(string returnUrl, bool generateState = false)
        {
            IdentityUser user = await UserManager.FindByIdAsync(User.Identity.GetUserId());

            if (user == null)
            {
                return null;
            }

            List<UserLoginInfoViewModel> logins = new List<UserLoginInfoViewModel>();

            foreach (IdentityUserLogin linkedAccount in user.Logins)
            {
                logins.Add(new UserLoginInfoViewModel
                {
                    LoginProvider = linkedAccount.LoginProvider,
                    ProviderKey = linkedAccount.ProviderKey
                });
            }

            if (user.PasswordHash != null)
            {
                logins.Add(new UserLoginInfoViewModel
                {
                    LoginProvider = LocalLoginProvider,
                    ProviderKey = user.UserName,
                });
            }

            return new ManageInfoViewModel
            {
                LocalLoginProvider = LocalLoginProvider,
                UserName = user.UserName,
                Logins = logins,
                ExternalLoginProviders = GetExternalLogins(returnUrl, generateState)
            };
        }

        [Authorize(Roles = "Admin")]
        [Route("ChangePassword")]
        public async Task<HttpResponseMessage> ChangePassword(ChangePasswordBindingModel model)
        {
            try
            {
                UserManager.RemovePassword(model.UserId);
                IdentityResult result = await UserManager.AddPasswordAsync(model.UserId, model.NewPassword);

                IHttpActionResult errorResult = GetErrorResult(result);

                if (errorResult != null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-2, result.Errors.ElementAt(0)));
                }
                else
                {
                    User_BLL user_bll = new User_BLL();
                    user_bll.CloseConnection();
                }
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Account.ChangePassword: " + e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
            }

            return Request.CreateResponse(HttpStatusCode.OK, 1);
        }

        [Route("ChangeMyPassword")]
        public async Task<HttpResponseMessage> ChangeMyPassword(ChangePasswordBindingModel model)
        {
            try
            {
                model.UserId = User.Identity.GetUserId();
                IdentityResult result = await UserManager.ChangePasswordAsync(model.UserId, model.OldPassword, model.NewPassword);

                IHttpActionResult errorResult = GetErrorResult(result);

                if (errorResult != null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-2, result.Errors.ElementAt(0)));
                }
                else
                {
                    User_BLL user_bll = new User_BLL();
                    int ret = user_bll.UserPasswordChanged(model.UserId);
                    user_bll.CloseConnection();
                }
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Account.ChangeMyPassword: " + e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
            }

            return Request.CreateResponse(HttpStatusCode.OK, 1);
        }

        [Authorize(Roles = "Admin, Operator")]
        [Route("ChangeRole")]
        public async Task<HttpResponseMessage> ChangeRole(ChangeRoleBindingModel model)
        {
            var currentUser = await UserManager.FindByNameAsync(model.UserName);

            try
            {
                if (currentUser == null)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-2, ""));

                // gli admin di tenant possono gestire solo utenti con ruolo Acs Operator
                if (Global.GetCurrentRoleID(this) == (int)Const.UserRoles.Operator && model.RoleNew != "AcsOperator")
                    return Request.CreateErrorResponse(HttpStatusCode.Unauthorized, DF.ErrMsg(-2, ""));

                var roleAddResult = await UserManager.RemoveFromRoleAsync(currentUser.Id, model.RoleNow);

                if (roleAddResult != null)
                {
                    IdentityResult resultNewRole1 = await UserManager.AddToRoleAsync(currentUser.Id, model.RoleNew); // associazione nuovo ruolo
                    return Request.CreateResponse(HttpStatusCode.OK, 1);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-3, ""));
                }
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, e.Message));
            }
        }

        [Authorize(Roles = "Admin")]
        [Route("DeleteRole")]
        public async Task<IHttpActionResult> DeleteRole(ChangeRoleBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var currentUser = await UserManager.FindByNameAsync(model.UserName);
            try
            {
                if (currentUser != null)
                {
                    var roleAddResult = await UserManager.RemoveFromRoleAsync(currentUser.Id, model.RoleNow);
                    if (roleAddResult != null)
                    {
                        return Ok();
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception e)
            {
                Console.Write(e);
                return null;
            }
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [Route("AddRole")]
        public async Task<IHttpActionResult> AddRole(ChangeRoleBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var currentUser = await UserManager.FindByNameAsync(model.UserName);
            try
            {

                if (currentUser != null)
                {
                    var roleAddResult = await UserManager.AddToRoleAsync(currentUser.Id, model.RoleNow);
                    if (roleAddResult != null)
                    {
                        return Ok();
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception e)
            {
                Console.Write(e);
                return null;
            }
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [Route("SetPassword")]
        public async Task<IHttpActionResult> SetPassword(SetPasswordBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            IdentityResult result = await UserManager.AddPasswordAsync(User.Identity.GetUserId(), model.NewPassword);
            IHttpActionResult errorResult = GetErrorResult(result);

            if (errorResult != null)
            {
                return errorResult;
            }

            return Ok();
        }

        //[Authorize(Roles = "Admin")]
        //[Route("AddExternalLogin")]
        //public async Task<IHttpActionResult> AddExternalLogin(AddExternalLoginBindingModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    Authentication.SignOut(DefaultAuthenticationTypes.ExternalCookie);

        //    AuthenticationTicket ticket = AccessTokenFormat.Unprotect(model.ExternalAccessToken);

        //    if (ticket == null || ticket.Identity == null || (ticket.Properties != null
        //        && ticket.Properties.ExpiresUtc.HasValue
        //        && ticket.Properties.ExpiresUtc.Value < DateTimeOffset.UtcNow))
        //    {
        //        return BadRequest("Errore di accesso esterno.");
        //    }

        //    ExternalLoginData externalData = ExternalLoginData.FromIdentity(ticket.Identity);

        //    if (externalData == null)
        //    {
        //        return BadRequest("L'accesso esterno è già associato a un account.");
        //    }

        //    IdentityResult result = await UserManager.AddLoginAsync(User.Identity.GetUserId(),
        //        new UserLoginInfo(externalData.LoginProvider, externalData.ProviderKey));

        //    IHttpActionResult errorResult = GetErrorResult(result);

        //    if (errorResult != null)
        //    {
        //        return errorResult;
        //    }

        //    return Ok();
        //}

        [Authorize(Roles = "Admin")]
        [Route("RemoveLogin")]
        public async Task<IHttpActionResult> RemoveLogin(RemoveLoginBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            IdentityResult result;

            if (model.LoginProvider == LocalLoginProvider)
            {
                result = await UserManager.RemovePasswordAsync(User.Identity.GetUserId());
            }
            else
            {
                result = await UserManager.RemoveLoginAsync(User.Identity.GetUserId(),
                    new UserLoginInfo(model.LoginProvider, model.ProviderKey));
            }

            IHttpActionResult errorResult = GetErrorResult(result);

            if (errorResult != null)
            {
                return errorResult;
            }

            return Ok();
        }

 
        [AllowAnonymous]
        [Route("ExternalLogins")]
        public IEnumerable<ExternalLoginViewModel> GetExternalLogins(string returnUrl, bool generateState = false)
        {
            IEnumerable<AuthenticationDescription> descriptions = Authentication.GetExternalAuthenticationTypes();
            List<ExternalLoginViewModel> logins = new List<ExternalLoginViewModel>();

            string state;

            if (generateState)
            {
                const int strengthInBits = 256;
                state = RandomOAuthStateGenerator.Generate(strengthInBits);
            }
            else
            {
                state = null;
            }

            foreach (AuthenticationDescription description in descriptions)
            {
                ExternalLoginViewModel login = new ExternalLoginViewModel
                {
                    Name = description.Caption,
                    Url = Url.Route("ExternalLogin", new
                    {
                        provider = description.AuthenticationType,
                        response_type = "token",
                        client_id = Startup.PublicClientId,
                        redirect_uri = new Uri(Request.RequestUri, returnUrl).AbsoluteUri,
                        state = state
                    }),
                    State = state
                };
                logins.Add(login);
            }

            return logins;
        }

        [Authorize(Roles = "Admin, Operator")]
        [Route("Register")]
        public async Task<HttpResponseMessage> Register(RegisterBindingModel model)
        {
            try
            {
                IdentityUser NewUser;
                IdentityResult CreateResult;
                IdentityResult AddRoleResult;
                IHttpActionResult errorResult;
                bool PwdChangeRequiredEnabled = false;
                RegisterResultModel Result = new RegisterResultModel();

                NewUser = new IdentityUser { UserName = model.UserName };
                CreateResult = await UserManager.CreateAsync(NewUser, model.Password);

                if (CreateResult.Errors.Count() > 0)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, CreateResult.Errors.ElementAt(0)));

                AddRoleResult = UserManager.AddToRole(NewUser.Id, model.RoleName);
                errorResult = GetErrorResult(CreateResult);

                if (errorResult != null)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, errorResult.ToString()));

                if (!AddRoleResult.Succeeded)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, AddRoleResult.ToString()));

                // gli admin di tenant possono gestire solo utenti con ruolo Acs Operator
                if (Global.GetCurrentRoleID(this) == (int)Const.UserRoles.Operator && model.RoleID != (int)Const.UserRoles.AcsOperator)
                    return Request.CreateErrorResponse(HttpStatusCode.Unauthorized, DF.ErrMsg(-2, ""));

                // add user to User table
                User user = new User();
                user.UserGivenName = model.GivenName;
                user.UserSurname = model.Surname;
                user.UserName = model.UserName;
                user.UserFiscalCode = model.FiscalCode;
                user.UserAspNetID = NewUser.Id;
                user.UserRoleID = model.RoleID;
                user.UserEmail = model.UserEmail;
                user.UserEmail2 = model.UserEmail2;
                user.UserPhone = model.UserPhone;
                user.UserPhone2 = model.UserPhone2;
                user.UserCompany = model.UserCompany;
                user.UserNotes = model.UserNotes;
                user.UserMaskPrivacy = model.UserMaskPrivacy;
                user.UserPwdChangeRequired = model.UserPwdChangeRequired;
                user.UserTenantID = model.TenantID;
                user.TenantsUpd = model.TenantsUpd;
                user.AcsBadgeClassificationUpd = model.AcsBadgeClassificationUpd;
                user.UserNotifyTelegram = model.UserNotifyTelegram;
                user.UserNotifyTelegramOn = model.UserNotifyTelegramOn;
                user.UserVirtualReception = model.UserVirtualReception;

                user.UserNotifyEmail = model.UserNotifyEmail;
                user.UserNotifyEmailOn = model.UserNotifyEmailOn;
                user.UserNotifySms = model.UserNotifySms;
                user.UserNotifySmsOn = model.UserNotifySmsOn;

                user.UserExpireDate = model.UserExpireDate;
                user.AuthType = "LC";

                User_BLL user_bll = new User_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                    LoggerOperator.Crud.CREATE,
                    LoggerOperator.Entity.USER,
                    Global.GetCurrentUserID(this), Global.GetCurrentRoleID(this), Global.GetCurrentTenantID(this),
                    user_bll);
                #endregion
                int UserID = user_bll.UserUpd(Global.GetCurrentUserID(this), user, ref PwdChangeRequiredEnabled);
                #region RDD LoggerOperator
                lo.SetNewValue(UserID);
                lo.StoreLog();
                #endregion
                user_bll.CloseConnection();

                if (PwdChangeRequiredEnabled)
                    //RDD aggiunta gestione password temporanea
                    Notifier.NotifyUserPwdChangeRequired(UserID, model.Password);

                Result.UserId = NewUser.Id;
                Result.ErrorMessage = "";

                return Request.CreateResponse(HttpStatusCode.OK, UserID);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Account.Register: " + e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
            }

        }

        /// <summary>
        /// Esegue la Login dell'utente  
        /// </summary>
        [AllowAnonymous]
        [HttpPost]
        [Route("LoginUserByIS")]
        public async Task<HttpResponseMessage> LoginUserByIS(LoginUserByISRequest loginRequest)
        {
            //var manager = HttpContext.Current.GetOwinContext().GetUserManager<UserManager<IdentityUser>>();
            //var user = await manager.FindAsync(loginRequest.Username, loginRequest.Password);
            //var userManager2 = new UserManager<IdentityUser>(new UserStore<IdentityUser>(new System.Data.Entity.DbContext("Data Source=172.18.4.59;Initial Catalog=Landscape_HERA;Persist Security Info=True;User ID=psim_user;Password=psim;MultipleActiveResultSets=true")));
            var user = await UserManager.FindAsync(loginRequest.Username, loginRequest.Password);
            var response = new LoginUserByISResponse()
            {
                Tenant = ""
            };
            if (user != null)
            {
                User_BLL user_bll = new User_BLL();
                User OneUser = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, loginRequest.Username, null, null)[0];
                response.Roles = user.Roles.First().Role.Name;
                response.Email = OneUser.UserEmail;
                response.ChangePassword = OneUser.UserPwdChangeRequired;
                response.Info = "Found";
                return Request.CreateResponse(System.Net.HttpStatusCode.OK, response);
            }
            response.Info = "Not Found";
            return Request.CreateResponse(System.Net.HttpStatusCode.NotFound, response);
        }

        /// <summary>
        /// cambia password all utente 
        /// </summary>
        [AllowAnonymous]
        [HttpPost]
        [Route("ChangePasswordIS")]
        public async Task<HttpResponseMessage> ChangePasswordIS(ChangePasswordISRequest request)
        {
            try
            {
                User_BLL user_bll = new User_BLL();
                User OneUser = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, request.Username, null, null)[0];
                
                IdentityResult result = await UserManager.ChangePasswordAsync(OneUser.UserAspNetID, request.OldPassword, request.NewPassword);

                IHttpActionResult errorResult = GetErrorResult(result);

                if (errorResult != null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-2, result.Errors.ElementAt(0)));
                }
                else
                {
                    int ret = user_bll.UserPasswordChanged(OneUser.UserAspNetID);
              
                }
                user_bll.CloseConnection();
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Account.ChangeMyPassword: " + e.Message);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
            }

            return Request.CreateResponse(HttpStatusCode.OK, 1);
        }

        //[OverrideAuthentication]
        //[HostAuthentication(DefaultAuthenticationTypes.ExternalBearer)]
        //[Route("RegisterExternal")]
        //public async Task<IHttpActionResult> RegisterExternal(RegisterExternalBindingModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

            //    ExternalLoginData externalLogin = ExternalLoginData.FromIdentity(User.Identity as ClaimsIdentity);

            //    if (externalLogin == null)
            //    {
            //        return InternalServerError();
            //    }

            //    IdentityUser user = new IdentityUser
            //    {
            //        UserName = model.UserName
            //    };
            //    user.Logins.Add(new IdentityUserLogin
            //    {
            //        LoginProvider = externalLogin.LoginProvider,
            //        ProviderKey = externalLogin.ProviderKey
            //    });
            //    IdentityResult result = await UserManager.CreateAsync(user);
            //    IHttpActionResult errorResult = GetErrorResult(result);

            //    if (errorResult != null)
            //    {
            //        return errorResult;
            //    }

            //    return Ok();
            //}

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UserManager.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Helper

        public IAuthenticationManager Authentication
        {
            get { return Request.GetOwinContext().Authentication; }
        }

        private IHttpActionResult GetErrorResult(IdentityResult result)
        {
            if (result == null)
            {
                return InternalServerError();
            }

            if (!result.Succeeded)
            {
                if (result.Errors != null)
                {
                    foreach (string error in result.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }

                if (ModelState.IsValid)
                {
                    return BadRequest();
                }

                return BadRequest(ModelState);
            }

            return null;
        }

        private class ExternalLoginData
        {
            public string LoginProvider { get; set; }
            public string ProviderKey { get; set; }
            public string UserName { get; set; }

            public IList<Claim> GetClaims()
            {
                IList<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.NameIdentifier, ProviderKey, null, LoginProvider));

                if (UserName != null)
                {
                    claims.Add(new Claim(ClaimTypes.Name, UserName, null, LoginProvider));
                }

                return claims;
            }

            public static ExternalLoginData FromIdentity(ClaimsIdentity identity)
            {
                if (identity == null)
                {
                    return null;
                }

                Claim providerKeyClaim = identity.FindFirst(ClaimTypes.NameIdentifier);

                if (providerKeyClaim == null || String.IsNullOrEmpty(providerKeyClaim.Issuer)
                    || String.IsNullOrEmpty(providerKeyClaim.Value))
                {
                    return null;
                }

                if (providerKeyClaim.Issuer == ClaimsIdentity.DefaultIssuer)
                {
                    return null;
                }

                return new ExternalLoginData
                {
                    LoginProvider = providerKeyClaim.Issuer,
                    ProviderKey = providerKeyClaim.Value,
                    UserName = identity.FindFirstValue(ClaimTypes.Name)
                };
            }
        }

        private static class RandomOAuthStateGenerator
        {
            private static RandomNumberGenerator _random = new RNGCryptoServiceProvider();

            public static string Generate(int strengthInBits)
            {
                const int bitsPerByte = 8;

                if (strengthInBits % bitsPerByte != 0)
                {
                    throw new ArgumentException("strengthInBits deve essere interamente divisibile per 8.", "strengthInBits");
                }

                int strengthInBytes = strengthInBits / bitsPerByte;

                byte[] data = new byte[strengthInBytes];
                _random.GetBytes(data);
                return HttpServerUtility.UrlTokenEncode(data);
            }
        }
        #endregion
    }
}