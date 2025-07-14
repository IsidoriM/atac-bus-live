using CallingClasses;
using Landscape.ActiveDirectory.Lib.Services;
using Landscape.Bridge.Helpers;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.Server.Models;
using Landscape.Server.Providers;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using WriteLog.Core;
using static Landscape.Server.Const;
using CallBridge;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Account")]
    public class AccountController : ApiController
    {
        private const string LocalLoginProvider = "Locale";

        public AccountController() : this(Startup.UserManagerFactory(), Startup.OAuthOptions.AccessTokenFormat)
        {
        }

        public AccountController(UserManager<IdentityUser> userManager, ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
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

        [CustomAuthorize]
        [Route("UserInfo")]
        public UserInfoViewModel GetUserInfo()
        {
            Tenant defaultTenant;
            List<Tenant> userTenants;
            ExternalLoginData externalLogin = ExternalLoginData.FromIdentity(User.Identity as ClaimsIdentity);

            User_BLL user_bll = new User_BLL();
            User user = user_bll.UserGet(-1, 0, 0, null, 0, 0, User.Identity.Name, null, null)[0];
            user_bll.CloseConnection();

            Tenant_BLL tenant_bll = new Tenant_BLL();
            userTenants = tenant_bll.TenantGet(user.UserID, 0, null, 0, 0);

            defaultTenant = userTenants.FirstOrDefault(_ => _.TenantID == user.UserTenantID);

            return new UserInfoViewModel
            {
                UserID = Global.GetCurrentUserID(this),
                UserName = user.UserName,
                UserGivenName = user.UserGivenName,
                UserSurname = user.UserSurname,
                HasRegistered = externalLogin == null,
                LoginProvider = externalLogin != null ? externalLogin.LoginProvider : null,
                RoleID = user.UserRoleID,
                RoleName = user.UserRoleName,
                //CommandsEnabled = ((UserRoleID == (int)Const.UserRoles.Admin || UserRoleID == (int)Const.UserRoles.Operator || UserRoleID == (int)Const.UserRoles.AcsOperator)) ||
                //                    (UserRoleID == (int)Const.UserRoles.ReadOnly && Global.EnableReadOnlyRoleCommands),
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
            // NON PIU' USATA
            //try
            //{
            //    Global.SetCurrentTenantID(this, TenantID);
            //    return Request.CreateResponse(HttpStatusCode.OK, TenantID);
            //}
            //catch (Exception e)
            //{
            //    Log.WriteError("ERROR AccountController.SetCurrentTenant: " + e.Message, "Account", "SetCurrentTenant", "Landscape.Bridge", e);

            //    if (ONE_Config.DebugMode)
            //        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
            //    else
            //        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            //}

             return Request.CreateResponse(HttpStatusCode.OK, 0);
        }

        void FixTemporanoNomeRuolo(int RoleID, ref ClaimsIdentity oAuthIdentity, ref ClaimsIdentity cookieIdentity)
        {
            string ApiRoleName = "";

            if(RoleID == 1)
                ApiRoleName = "Admin";
            else if(RoleID == 2)
                ApiRoleName = "Operator";
            else if(RoleID == 3)
                ApiRoleName = "ReadOnly";
            else if(RoleID == 4)
                ApiRoleName = "System";
            else if(RoleID == 5)
                ApiRoleName = "Technician";
            else if(RoleID == 6)
                ApiRoleName = "AcsOperator";
            else if(RoleID == 7)
                ApiRoleName = "NotifyOnly";
            else // ruolo sconosciuto dalle api, lo forzo ad admin
                ApiRoleName = "Admin";

            Global.UpdateClaim(oAuthIdentity, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", ApiRoleName);
            Global.UpdateClaim(cookieIdentity, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", ApiRoleName);
        }

        [AllowAnonymous]
        [Route("Login")]
        public async Task<IHttpActionResult> Login(LoginViewModel model)
        {
            ClaimsIdentity oAuthIdentity = new ClaimsIdentity();
            ClaimsIdentity cookieIdentity = new ClaimsIdentity();

            User OneUser = new User() { UserName = model.UserName };
            string clientIp = HttpContext.Current.Request.UserHostAddress ?? "sconosciuto";

            if(clientIp == "127.0.0.1" || clientIp == "::1")
                clientIp = "server locale";

            try
            {
                IdentityUser user = null;
                cookieIdentity.AddClaim(new Claim("OneClientIP", clientIp));
                cookieIdentity.AddClaim(new Claim("OneSessionID", Guid.NewGuid().ToString()));
                cookieIdentity.AddClaim(new Claim("OneUserName", model.UserName));
                
                var useAd = Global.EnableLoginActiveDirectory;

                #region Recupero l'utente da Landscape
                if (useAd)
                {
                    string _server = ConfigurationManager.AppSettings["LdapServer"];
                    string _sserver = ConfigurationManager.AppSettings["SLdapServer"];
                    int _port = int.Parse(ConfigurationManager.AppSettings["LdapPort"]);
                    int _sport = int.Parse(ConfigurationManager.AppSettings["SLdapPort"]);
                    bool _useSsl = bool.Parse(ConfigurationManager.AppSettings["UseSSL"]);
                    string _baseDn = ConfigurationManager.AppSettings["BaseDn"];
                    string _domain = ConfigurationManager.AppSettings["LdapDomain"];

                    string server = _useSsl ? _sserver : _server;
                    int port = _useSsl ? _sport : _port;

                    var configService = new ActiveDirectoryConfigService(
                        domain: _useSsl ? _sserver : _server,
                        node: $"LDAP://{server}/{_baseDn}",
                        userName: model.UserName,
                        password: model.Password,
                        impersonale: false
                        );

                    var userService = new UserService(configService);

                    // validate AD credential for the user
                    if (userService.ValidateCredentials(model.UserName, model.Password))
                    {
                        // cehck if user exists in the database
                        user = await UserManager.FindByNameAsync(model.UserName);

                        // if user does not exist, create it
                        if (user == null)
                        {
                            // get user's group from AD
                            GroupService gs = new GroupService(configService);
                            var userGoups = gs.GetUserGroups(model.UserName);

                            if (userGoups == null)
                            {
                                AuditTrailController.Add(cookieIdentity, AdtAction.LOGIN_DENIED, AdtType.WARNING, 0, AdtEntityType.USER, Request, 
                                                        $"Login Non Autorizzato. Nessun gruppo associato all'utente {model.UserName}.");
                                return Unauthorized();
                            }

                            // get all AD roles mapped in database
                            Role_BLL role_bll = new Role_BLL();
                            var adRoles = role_bll.GetAdRoles();

                            if (adRoles == null || adRoles.Count == 0)
                            {
                                AuditTrailController.Add(cookieIdentity, AdtAction.LOGIN_DENIED, AdtType.WARNING, 0, AdtEntityType.USER, Request, 
                                                        $"Login Non Autorizzato. Nessun ruolo associato all'utente {model.UserName}..");
                                return Unauthorized();
                            }

                            // check if user belongs to any of the AD roles mapped in database
                            var adRole = adRoles
                                        .FirstOrDefault(x => userGoups
                                                            .Select(y => y.ToUpper())
                                                            .Contains(x.AdRoleName.ToUpper())
                                                        );

                            if (adRole == null)
                            {
                                AuditTrailController.Add(cookieIdentity, AdtAction.LOGIN_DENIED, AdtType.WARNING, 0, AdtEntityType.USER, Request, 
                                                        $"Login Non Autorizzato. Nessun ruolo associato all'utente {model.UserName}..");

                                return Unauthorized();
                            }

                            var tenants = role_bll.GetRoleTenants(adRole.AdRoleID.Value);
                            if (tenants == null)
                            {
                                AuditTrailController.Add(cookieIdentity, AdtAction.LOGIN_DENIED, AdtType.WARNING, 0, AdtEntityType.USER, Request, 
                                                        $"Login Non Autorizzato. Nessun tenant associato al ruolo. {model.UserName}.");
                                return Unauthorized();
                            }

                            // create a new user in the database
                            var uN = userService.GetUserADProp(model.UserName);
                            IdentityUser NewUser;
                            IdentityResult CreateResult;
                            IdentityResult AddRoleResult;
                            bool PwdChangeRequiredEnabled = false;
                            RegisterBindingModel reg = new RegisterBindingModel()
                            {
                                UserName = model.UserName,
                                RoleID = adRole.RoleID.Value,
                                RoleName = adRole.AdRoleName,
                                GivenName = uN.GivenName,
                                Surname = uN.Surname,
                                UserEmail = uN.EmailAddress
                            };
                            NewUser = new IdentityUser { UserName = reg.UserName };
                            CreateResult = await UserManager.CreateAsync(NewUser);
                            AddRoleResult = UserManager.AddToRole(NewUser.Id, "Admin");
                            User userAD = new User();
                            userAD.UserName = reg.UserName;
                            userAD.UserAspNetID = NewUser.Id;
                            userAD.UserRoleID = reg.RoleID;
                            userAD.UserGivenName = reg.GivenName;
                            userAD.UserSurname = reg.Surname;
                            userAD.UserEmail = reg.UserEmail;
                            userAD.UserTenantID = 1;
                            userAD.AuthType = "AD";
                            userAD.TenantsUpd = tenants;
                            userAD.AcsBadgeClassificationUpd = new int[0];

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
                    }
                }
                else
                {
                    user = await UserManager.FindAsync(model.UserName, model.Password);

                    if (user != null)
                    {
                        User_BLL user_bll = new User_BLL();
                        OneUser = user_bll.UserGet(-1, 0, 0, null, 0, 0, model.UserName, null, null)[0];

                        if (OneUser.UserExpireDate.HasValue && DateTime.Today > OneUser.UserExpireDate.Value)
                        {
                            AuditTrailController.Add(cookieIdentity, AdtAction.LOGIN_DENIED, AdtType.WARNING, 0,
                                                    AdtEntityType.USER, Request, $"Login Non Autorizzato per l'utente {model.UserName}: Account scaduto.");

                            return Unauthorized();
                        }
                    }

                }
                #endregion

                int userID = -1;
                string userName = "";
                int userRoleID = -1;
                int userTenantID = -1;
                bool hasRegistered = user != null;
                User_BLL userInfo_bll = new User_BLL();
                ExternalLoginData externalLogin = ExternalLoginData.FromIdentity(User.Identity as ClaimsIdentity);

                OneUser = userInfo_bll.UserGet(-1, 0, 0, null, 0, 0, model.UserName, null, null)[0];

                if (hasRegistered)
                {
                    Authentication.SignOut(DefaultAuthenticationTypes.ExternalCookie);
                    oAuthIdentity = await UserManager.CreateIdentityAsync(user, OAuthDefaults.AuthenticationType);
                    cookieIdentity = await UserManager.CreateIdentityAsync(user, CookieAuthenticationDefaults.AuthenticationType);

                    // i nomi dei ruoli nella tabella Role devono coincidere con quelli della tabella AspNetRoles
                    // perché i ruoli ora sono dinamici e possono essere creati e modificati
                    // però negli Authorize delle api del bridge i nomi sono ancora fissi, quindi per farli funzionare
                    // al momento finché questi non verranno sostituiti con la nuova logica, vanno corretti al login
                    FixTemporanoNomeRuolo(OneUser.UserRoleID, ref oAuthIdentity, ref cookieIdentity);

                    oAuthIdentity.Label = OneUser.UserID.ToString();
                    cookieIdentity.Label = OneUser.UserID.ToString();
                    cookieIdentity.AddClaim(new Claim("OneClientIP", clientIp));
                    cookieIdentity.AddClaim(new Claim("OneSessionID", Guid.NewGuid().ToString()));
                    cookieIdentity.AddClaim(new Claim("OneUserName", model.UserName));
                    cookieIdentity.AddClaim(new Claim("OneUserID", OneUser.UserID.ToString()));
                    cookieIdentity.AddClaim(new Claim("OneRoleID", OneUser.UserRoleID.ToString()));
                    cookieIdentity.AddClaim(new Claim("OneUserGivenName", OneUser.UserGivenName));
                    cookieIdentity.AddClaim(new Claim("OneUserSurname", OneUser.UserSurname));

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

                    AuditTrailController.Add(cookieIdentity, AdtAction.LOGIN_SUCCESS, AdtType.INFO, 0, AdtEntityType.USER, Request, OneUser);
                    return Ok();
                }
                else
                {
                    AuditTrailController.Add(cookieIdentity, AdtAction.LOGIN_DENIED, AdtType.WARNING, 0, AdtEntityType.USER, Request, OneUser);
                    return Unauthorized();
                }
                
            }
            catch (Exception e)
            {
               // qui non ho ancora letto i cookie quindi non ho i claims: devo passargli quelli generati per il login (cookieIdentity),
               // ma in tutti gli altri casi gli va passato this
               return (IHttpActionResult)e.Handle(Request, cookieIdentity, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        //NON USATA
        //[Route("Logout")]
        //public IHttpActionResult Logout()
        //{
        //    LogParCom logCom = new LogParCom()
        //    {
        //        User = Authentication.User.Identity.Name,
        //        IpAdress = "NoIpAdr",
        //        Thread = "Account",
        //        Microservizio = "Landscape.Bridge"
        //    };
        //    LogPar log = new LogPar()
        //    {
        //        Logger = "Logout",
        //        Message = "Disconnessione Utente"
        //    };
        //    Logging.WriteLog(log, logCom, 4, null);
        //    Authentication.SignOut(CookieAuthenticationDefaults.AuthenticationType);
        //    return Ok();
        //}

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
            User_BLL user_bll;
            User user = new DB.DML.User();

            try
            {
                user_bll = new User_BLL();
                user = user_bll.UserGet(-1, 0, 0, model.UserId, 0, 0, "", "", "")[0];
                user_bll.CloseConnection();

                UserManager.RemovePassword(model.UserId);
                IdentityResult result = await UserManager.AddPasswordAsync(model.UserId, model.NewPassword);

                IHttpActionResult errorResult = GetErrorResult(result);

                if (errorResult != null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-2, result.Errors.ElementAt(0)));
                }
            }
            catch (Exception e)
            {
               return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            AuditTrailController.Add(this, AdtAction.CHANGE_PASSWORD, AdtType.INFO, 0, AdtEntityType.USER, Request, user);
            return Request.CreateResponse(HttpStatusCode.OK, 1);
        }

        [Route("ChangeMyPassword")]
        public async Task<HttpResponseMessage> ChangeMyPassword(ChangePasswordBindingModel model)
        {
            User_BLL user_bll;
            User user = new DB.DML.User();

            try
            {
                user_bll = new User_BLL();
                model.UserId = User.Identity.GetUserId();
                user = user_bll.UserGet(-1, 0, 0, model.UserId, 0, 0, "", "", "")[0];
                
                IdentityResult result = await UserManager.ChangePasswordAsync(model.UserId, model.OldPassword, model.NewPassword);
                IHttpActionResult errorResult = GetErrorResult(result);

                if (errorResult != null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-2, result.Errors.ElementAt(0)));
                }
                else
                {
                    int ret = user_bll.UserPasswordChanged(model.UserId);
                    AuditTrailController.Add(this, AdtAction.CHANGE_PASSWORD, AdtType.INFO, 0, AdtEntityType.USER, Request, user);
                }

                user_bll.CloseConnection();
            }
            catch (Exception e)
            {
               return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            return Request.CreateResponse(HttpStatusCode.OK, 1);
        }

        [Authorize(Roles = "Admin, Operator")]
        [Route("ChangeRole")]
        public async Task<HttpResponseMessage> ChangeRole(ChangeRoleBindingModel model)
        {
            User_BLL user_bll;
            User user = new DB.DML.User();
            Role_BLL role_bll = new Role_BLL();
            Role newRole = new Role(); 
            var currentUser = await UserManager.FindByNameAsync(model.UserName);

            try
            {
                if (currentUser == null)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-2, ""));

                //// gli admin di tenant possono gestire solo utenti con ruolo Acs Operator
               // if (Global.GetCurrentRoleID(this) == (int)Const.UserRoles.Operator && model.RoleNew != "AcsOperator")
                //    return Request.CreateErrorResponse(HttpStatusCode.Unauthorized, DF.ErrMsg(-2, ""));

                var roleAddResult = await UserManager.RemoveFromRoleAsync(currentUser.Id, model.RoleNow);

                if (roleAddResult != null)
                {
                    IdentityResult resultNewRole1 = await UserManager.AddToRoleAsync(currentUser.Id, model.RoleNew); // associazione nuovo ruolo

                    user_bll = new User_BLL();
                    user = user_bll.UserGet(-1, 0, 0, "", 0, 0, model.UserName, "", "")[0];
                    user_bll.CloseConnection();

                    role_bll = new Role_BLL();
                    newRole = role_bll.RoleGet(0).FirstOrDefault(_ => _.RoleName == model.RoleNew);
                    role_bll.CloseConnection();

                    user.UserRoleID = (int)newRole.RoleID;
                    user.UserRoleName = newRole.RoleName;

                    AuditTrailController.Add(this, AdtAction.CHANGE_ROLE, AdtType.INFO, 0, AdtEntityType.USER, Request, user);
                    return Request.CreateResponse(HttpStatusCode.OK, 1);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-3, ""));
                }
            }
            catch (Exception e)
            {
               return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        //NON USATA
        //[Authorize(Roles = "Admin")]
        //[Route("DeleteRole")]
        //public async Task<IHttpActionResult> DeleteRole(ChangeRoleBindingModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var currentUser = await UserManager.FindByNameAsync(model.UserName);
        //    try
        //    {
        //        if (currentUser != null)
        //        {
        //            var roleAddResult = await UserManager.RemoveFromRoleAsync(currentUser.Id, model.RoleNow);
        //            if (roleAddResult != null)
        //            {
        //                return Ok();
        //            }
        //            else
        //            {
        //                return null;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        Console.Write(e);
        //        return null;
        //    }
        //    return Ok();
        //}

        //NON USATA
        //[Authorize(Roles = "Admin")]
        //[Route("AddRole")]
        //public async Task<IHttpActionResult> AddRole(ChangeRoleBindingModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var currentUser = await UserManager.FindByNameAsync(model.UserName);
        //    try
        //    {

        //        if (currentUser != null)
        //        {
        //            var roleAddResult = await UserManager.AddToRoleAsync(currentUser.Id, model.RoleNow);
        //            if (roleAddResult != null)
        //            {
        //                return Ok();
        //            }
        //            else
        //            {
        //                return null;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        Console.Write(e);
        //        return null;
        //    }
        //    return Ok();
        //}

        //NON USATA
        //[Authorize(Roles = "Admin")]
        //[Route("SetPassword")]
        //public async Task<IHttpActionResult> SetPassword(SetPasswordBindingModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    IdentityResult result = await UserManager.AddPasswordAsync(User.Identity.GetUserId(), model.NewPassword);
        //    IHttpActionResult errorResult = GetErrorResult(result);

        //    if (errorResult != null)
        //    {
        //        return errorResult;
        //    }

        //    return Ok();
        //}

        //NON USATA
        //[Authorize(Roles = "Admin")]
        //[Route("RemoveLogin")]
        //public async Task<IHttpActionResult> RemoveLogin(RemoveLoginBindingModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    IdentityResult result;

        //    if (model.LoginProvider == LocalLoginProvider)
        //    {
        //        result = await UserManager.RemovePasswordAsync(User.Identity.GetUserId());
        //    }
        //    else
        //    {
        //        result = await UserManager.RemoveLoginAsync(User.Identity.GetUserId(),
        //            new UserLoginInfo(model.LoginProvider, model.ProviderKey));
        //    }

        //    IHttpActionResult errorResult = GetErrorResult(result);

        //    if (errorResult != null)
        //    {
        //        return errorResult;
        //    }

        //    return Ok();
        //}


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
                Role_BLL role_bll = new Role_BLL();
                User_BLL user_bll;

                model.RoleName = role_bll.RoleGet(model.RoleID)[0].RoleName;
                role_bll.CloseConnection();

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

                user_bll = new User_BLL();
                int UserID = user_bll.UserUpd(Global.GetCurrentUserID(this), user, ref PwdChangeRequiredEnabled);
                user = user_bll.UserGet(-1, UserID, 0, "", 0, 0, "", "", "")[0];
                AuditTrailController.Add(this, AdtAction.ADD, AdtType.INFO, 0, AdtEntityType.USER, Request, user);
                user_bll.CloseConnection();

                // if (PwdChangeRequiredEnabled)
                //NOTIFICA DA GESTIRE
                //Notifier.NotifyUserPwdChangeRequired(UserID, model.Password);

                Result.UserId = NewUser.Id;
                Result.ErrorMessage = "";

                return Request.CreateResponse(HttpStatusCode.OK, UserID);
            }
            catch (Exception e)
            {
               return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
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
                User OneUser = user_bll.UserGet(-1, 0, 0, null, 0, 0, loginRequest.Username, null, null)[0];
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
                User OneUser = user_bll.UserGet(-1, 0, 0, null, 0, 0, request.Username, null, null)[0];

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
               return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            return Request.CreateResponse(HttpStatusCode.OK, 1);
        }

      /*  protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UserManager.Dispose();
            }

            base.Dispose(disposing);
        }*/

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