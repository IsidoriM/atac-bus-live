using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Threading;
using System.Globalization;
using Landscape.Client;
using System.Configuration;
using System.Web.Hosting;



using Owin;
using Microsoft.Owin;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Owin.Security;
using System.Net.Security;
using System.Security.Principal;
using Microsoft.Owin.Infrastructure;
using Microsoft.Owin.Host.SystemWeb;
using Landscape.Web.Properties;

[assembly: OwinStartup(typeof(Landscape.Web.Startup))]

namespace Landscape.Web
{
    //FG
    public class FakeCertificateValidator : ICertificateValidator
    {
        public bool Validate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
    }
    public class SameSiteCookieManager : ICookieManager
    {
        private readonly ICookieManager _innerManager;

        public SameSiteCookieManager() : this(new CookieManager())
        {
        }

        public SameSiteCookieManager(ICookieManager innerManager)
        {
            _innerManager = innerManager;
        }

        public void AppendResponseCookie(IOwinContext context, string key, string value,
                                         CookieOptions options)
        {
            CheckSameSite(context, options);
            _innerManager.AppendResponseCookie(context, key, value, options);
        }

        public void DeleteCookie(IOwinContext context, string key, CookieOptions options)
        {
            CheckSameSite(context, options);
            _innerManager.DeleteCookie(context, key, options);
        }

        public string GetRequestCookie(IOwinContext context, string key)
        {
            return _innerManager.GetRequestCookie(context, key);
        }

        private void CheckSameSite(IOwinContext context, CookieOptions options)
        {
            if (options.SameSite == Microsoft.Owin.SameSiteMode.None && DisallowsSameSiteNone(context))
            {
                options.SameSite = null;
            }
        }

        public static bool DisallowsSameSiteNone(IOwinContext context)
        {
            // TODO: Use your User Agent library of choice here.
            var userAgent = context.Request.Headers["User-Agent"];
            if (string.IsNullOrEmpty(userAgent))
            {
                return false;
            }
            //return userAgent.Contains("BrokenUserAgent") ||
            //       userAgent.Contains("BrokenUserAgent2");     
            return /*userAgent.Contains("Chrome") ||*/
                   userAgent.Contains("Safari");
        }
    }
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.MapSignalR(new HubConfiguration()
            {

                EnableJSONP = true
            });

            var ClientId = "";
            var ClientSecret = "";
            if (Properties.Settings.Default.PsimMode)
            {
                ClientId = "landscapeclient_psim";
                ClientSecret = "secretlandscape_psim";
            }
            else
            {
                ClientId = "landscapeclient_acs";
                ClientSecret = "secretlandscape_acs";
            }

       
                if (Properties.Settings.Default.EnableIdentityServer)
            {

                //GlobalHost.HubPipeline.RequireAuthentication();
                app.UseCookieAuthentication(new CookieAuthenticationOptions
                {
                    AuthenticationType = "Cookies",
                    CookieName = Properties.Settings.Default.PsimMode ? "PSIM" : "ACS",
                    CookieSameSite = Microsoft.Owin.SameSiteMode.None,
                    CookieSecure=CookieSecureOption.Always
                    
                }) ;

                app.UseOpenIdConnectAuthenticationPatched(new OpenIdConnectAuthenticationOptions
                {

                    //FG
                    CookieManager = new SameSiteCookieManager(new SystemWebCookieManager()),
                    
                    BackchannelCertificateValidator = new FakeCertificateValidator(),

                    Authority = Properties.Settings.Default.IdentityServerUrl,
                    ClientId = ClientId,
                    ClientSecret = ClientSecret,
                    RedirectUri = Properties.Settings.Default.BaseUrl + "/signin-oidc",
                    
                    PostLogoutRedirectUri = Properties.Settings.Default.IdentityServerUrl, //Same value as set on Config.cs on IdentityServer 
                    ResponseType = "id_token token", // to get id_token + access_token 
                                                     //RequireHttpsMetadata = false,

                    TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {

                        NameClaimType = "name",
                        RoleClaimType = "roleLandscape",
                        ValidateIssuer = false,
                        

                    },
                   

                    Notifications = new OpenIdConnectAuthenticationNotifications
                    {
                       
                        SecurityTokenValidated = notification =>
                        {

                        //User_BLL user_bll = new User_BLL();
                        //var username = notification.AuthenticationTicket.Identity.GetUserName();
                        //User OneUser = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, username, null, null)[0];
                        notification.AuthenticationTicket.Identity.AddClaim(new Claim("id_token", notification.ProtocolMessage.IdToken));
                        notification.AuthenticationTicket.Identity.AddClaim(new Claim("access_token", notification.ProtocolMessage.AccessToken));
                        //if (!notification.AuthenticationTicket.Identity.Claims.Any(x => x.Type == "roleLandscape"))
                        //{
                        //    notification.AuthenticationTicket.Properties.RedirectUri = Properties.Settings.Default.IdentityServerUrl + "/Home/Unathorized";
                        //}
                        
                        return Task.FromResult(0);
                        },

                        RedirectToIdentityProvider = notification =>
                        {

                            if (notification.ProtocolMessage.RequestType == OpenIdConnectRequestType.Logout)
                            {
                                var token = notification.OwinContext.Authentication.User?.Claims.FirstOrDefault(x => x.Type == "id_token");
                                if (token != null)
                                {
                                    notification.ProtocolMessage.IdTokenHint = token.Value;
                                }
                            }

                            return Task.FromResult(0);
                        },


                    },
                    Scope = "openid landscape ApiLandscape profile email",
                    SignInAsAuthenticationType = "Cookies"
                });
            }
        }
    }
    

    public class Global : System.Web.HttpApplication
    {
        static ThreadTimer TimerClients;

        protected void Application_Start(object sender, EventArgs e)
        {
            //Properties.Settings.Default.UpdateFromEnv("ServerUrl");


            //var s = Properties.Settings.Default.ServerUrl;


            Application["AppStartDate"] = DateTime.Now;
            Application["Version"] = Properties.Settings.Default.Version;
            Application["LockEnabled"] = Properties.Settings.Default.LockEnabled;
            Application["LockModalHideTimeoutMs"] = Properties.Settings.Default.LockModalHideTimeoutMs;
            Application["LockModalLockTimeoutMs"] = Properties.Settings.Default.LockModalLockTimeoutMs;
            Application["StreamingDeviceTypeID"] = Properties.Settings.Default.StreamingDeviceTypeID;
            Application["BrowserDeviceID"] = Properties.Settings.Default.BrowserDeviceID;
            Application["StreamingCommandTypeID"] = Properties.Settings.Default.StreamingCommandTypeID;
            Application["LicenseCheck"] = Properties.Settings.Default.LicenseCheck;
            Application["DefaultSiteID"] = Properties.Settings.Default.DefaultSiteID;
            Application["EnableMulticastStreaming"] = Properties.Settings.Default.EnableMulticastStreaming;
            Application["PsimMode"] = Properties.Settings.Default.PsimMode;
            Application["CheckPermissions"] = Properties.Settings.Default.CheckPermissions;
            Application["Zoomable"] = Properties.Settings.Default.Zoomable;

            Application["EnableIdentityServer"] = Properties.Settings.Default.EnableIdentityServer;
            Application["EnableTokenMobile"] = Properties.Settings.Default.EnableTokenMobile;

            Application["CamWidthAttribID"] = Properties.Settings.Default.CamWidthAttribID;
            Application["CamHeightAttribID"] = Properties.Settings.Default.CamHeightAttribID;
            Application["CamFpsAttribID"] = Properties.Settings.Default.CamFpsAttribID;
            Application["CamUrlAttribID"] = Properties.Settings.Default.CamUrlAttribID;
            Application["CamUsernameAttribID"] = Properties.Settings.Default.CamUsernameAttribID;
            Application["CamPasswordAttribID"] = Properties.Settings.Default.CamPasswordAttribID;
            Application["CamPtzEnabledMultiAttribStateID"] = Properties.Settings.Default.CamPtzEnabledMultiAttribStateID;
            Application["CamPtzCommandTypeID"] = Properties.Settings.Default.CamPtzCommandTypeID;
            Application["StreamSettings"] = Properties.Settings.Default.StreamSettings;
            Application["AutoLogoutWarningTimeout"] = Properties.Settings.Default.AutoLogoutWarningTimeout;
            Application["AutoLogoutTimoutNow"] = Properties.Settings.Default.AutoLogoutTimoutNow;
            Application["AutoLogoutEnable"] = Properties.Settings.Default.AutoLogoutEnable;
            Application["ImportEnable"] = Properties.Settings.Default.ImportEnable;
            Application["AreaEnable"] = Properties.Settings.Default.AreaEnable;
            Application["FeedbackCommandTypeID"] = Properties.Settings.Default.FeedbackCommandTypeID;
            Application["EnableExernalFeedback"] = Properties.Settings.Default.EnableExernalFeedback;
            Application["SessionTimeoutSec"] = Properties.Settings.Default.SessionTimeoutSec;
            Application["SessionInactivityTimeoutSec"] = Properties.Settings.Default.SessionInactivityTimeoutSec;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("it-IT");
            TimerClients = new ThreadTimer(Properties.Settings.Default.ClientAliveCheckMs);
            TimerClients.Elapsed += TimerClients_Elapsed;
            TimerClients.Start();
            Application["LanguagePath"] = HttpRuntime.AppDomainAppPath + "lang\\" + Properties.Settings.Default.Language;

            VideoManager.Init(Application["StreamSettings"].ToString());

            Log.WriteInfo("APPLICATION STARTED");
        }

        void TimerClients_Elapsed(object sender, EventArgs e)
        {
            //Glb.RemoveOldClients();
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Log.WriteInfo($"APPLICATION ERROR: {Server.GetLastError().GetBaseException().Message}");
        }

        protected void Application_End(object sender, EventArgs e)
        {
            Log.WriteInfo($"APPLICATION END ({HostingEnvironment.ShutdownReason})");
        }

        protected void Session_End(Object sender, EventArgs e)
        {
            Log.WriteInfo($"SESSION END (ID: {Session.SessionID})");
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Log.WriteInfo($"SESSION STARTED (ID: {Session.SessionID})");
        }

        protected void Application_BeginRequest()
        {
            consts.Init(Application);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddDays(-1));
            Response.Cache.SetNoStore();
            Response.Cache.SetProxyMaxAge(new TimeSpan(0, 0, 0));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        }
    }
}