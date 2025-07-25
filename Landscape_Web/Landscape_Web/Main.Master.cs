using System;
using System.Web;
using System.Linq;
using System.Web.UI;
using Newtonsoft.Json;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Net;
using Landscape.DB.DML;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OpenIdConnect;

namespace Landscape.Web
{
    public partial class Main : System.Web.UI.MasterPage
    {
        protected DB.DML.Tenant currentTenant =null;
        protected List<DB.DML.Tenant> tenants= new List<DB.DML.Tenant>();
        protected bool isLogged = false;
        protected bool isPageExt = false;
        protected bool isPageOnlyLeft = false;


        void CheckSessionTimeout()
        {
           // if(HttpContext.Current.IsDebuggingEnabled)
            //    return;

            // tempo massimo di inattività controllato ad ogni richiesta di una pagina (viene controllato anche via javascript)
            if((long)Application["SessionInactivityTimeoutSec"] > 0)
            { 
                if (Session["LastRequestStartTime"] == null)
                {
                    Session["LastRequestStartTime"] = DateTime.Now;
                }
                else
                {
                    DateTime startTime = (DateTime)Session["LastRequestStartTime"];

                    if (DateTime.Now.Subtract(startTime).TotalSeconds > (long)Application["SessionInactivityTimeoutSec"])
                    {
                        Session.Abandon();
                        Response.Redirect("Login.aspx?logout=1");
                    }
                    else
                    {
                        Session["LastRequestStartTime"] = DateTime.Now;
                    }
                }
            }

            // tempo massimo di sessione a partire dal logon (a prescindere dall'attività)
            if((long)Application["SessionTimeoutSec"] > 0)
            { 
                if (Session["LogonStartTime"] == null)
                {
                    return; //non ho ancora fatto il login
                }
                else
                {
                    DateTime startTime = (DateTime)Session["LogonStartTime"];

                    if (DateTime.Now.Subtract(startTime).TotalSeconds > (long)Application["SessionTimeoutSec"])
                    {
                        Session.Abandon();
                        Response.Redirect("Login.aspx?logout=1");
                    }
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["VARS"] == null)
            {
                isLogged = false;
                return;
            }

            CheckSessionTimeout();

            //disable browser cache
            //HttpContext.Current.Response.Cache.SetAllowResponseInBrowserHistory(false);
            //HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //HttpContext.Current.Response.Cache.SetNoStore();
            //Response.Cache.SetExpires(DateTime.Now.AddSeconds(60));
            //Response.Cache.SetValidUntilExpires(true);
        }

        private void Page_Init(object sender, EventArgs e)
        {
            if (!(bool)Application["EnableIdentityServer"])
            {
                Landscape.Web.SessionVariables session = (Landscape.Web.SessionVariables)System.Web.HttpContext.Current.Session["VARS"];
                if (session != null)
                {
                    CheckSession(session);
                }
                else
                {
                    isLogged = false;
                    String currentPageName = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                    if (currentPageName != "Login.aspx")
                    {

                        String UrlRef = "";

                        if (Request.FilePath != "/login.aspx")
                            UrlRef = "?ref=" + Request.RawUrl;

                        Response.Redirect("Login.aspx" + UrlRef, false);
                    }
                }
            }
            else { 
            Landscape.Web.SessionVariables session = (Landscape.Web.SessionVariables)System.Web.HttpContext.Current.Session["VARS"];
            if (!Request.IsAuthenticated)
            {
                if (Session != null && Session["VARS"] != null)
                {
                    SessionVariables vars = (SessionVariables)Session["VARS"];
                    Glb.RemoveClient(vars.ClientID);
                }
                //renderizza verso Identity Serve con URl di ritono quello di adesso
                //var contex = HttpContext.Current.GetOwinContext();

                HttpContext.Current.GetOwinContext().Authentication.Challenge(
                    
                    new AuthenticationProperties
                    {
                        RedirectUri = Request.Url.AbsoluteUri,
                    },
                    OpenIdConnectAuthenticationDefaults.AuthenticationType);
            }
            else
            {
                if (session != null)
                {
                        var owin = Request.GetOwinContext();
                        CheckSession(session);
                }
                else
                {
                    //salvare cookie per le chiamate signalr
                    var claimIdentity = new ClaimsIdentity(Thread.CurrentPrincipal.Identity);
                    var accessToken = claimIdentity.Claims.FirstOrDefault(x => x.Type == "access_token");
                    Response.Cookies.Add(new HttpCookie("access_token", accessToken.Value));
                    var user = claimIdentity.Claims.FirstOrDefault(x => x.Type == "username");
                        
                        if (!claimIdentity.Claims.Any(x => x.Type == "roleLandscape"))     
                        //if(claimIdentity.RoleClaimType!= "roleLandscape")
                        {
                            Response.Redirect( Properties.Settings.Default.IdentityServerUrl + "/Home/Unathorized");
                        }
                        var clientID = Glb.SetConnectionToken(new Uri(Properties.Settings.Default.ServerUrl), new Cookie("access_token", accessToken.Value), Session);
                        if (!string.IsNullOrEmpty(clientID))
                        {


                            //serve per riuscire a ricever le info utente e settarlo
                            Client.UserInfoViewModel UserInfo = Glb.Api(clientID).GetUserInfo().Result;
                            if (UserInfo != null)
                            {
                                SessionVariables Vars =
                                    new SessionVariables(UserInfo.UserID,
                                                            UserInfo.UserName,
                                                            UserInfo.UserGivenName,
                                                            UserInfo.UserSurname,
                                                            UserInfo.RoleID,
                                                            UserInfo.RoleName,
                                                            -1,
                                                            new SiteInfo(),
                                                            clientID,
                                                            UserInfo.CommandsEnabled,
                                                            UserInfo.MaskPrivacy,
                                                            UserInfo.PwdChangeRequired,
                                                            UserInfo.TenantID,
                                                            UserInfo.Tenants,
                                                            UserInfo.VrReception,
                                                            UserInfo.PrivateIP,
                                                            UserInfo.SecurityView);

                                Session["VARS"] = Vars;

                                Response.Redirect(Request.Url.AbsoluteUri, true);

                            }
                        }
                    }
                }
            }
       }

        private void CheckSession(SessionVariables session)
        {
            isLogged = true;
            tenants = session.Tenants;
            currentTenant = session.Tenants.Where(x => x.TenantID == session.TenantID).FirstOrDefault();
            //RDD page EXT
            String currentPageName = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
            if (currentPageName == "ViewLocationExt.aspx" || currentPageName == "CameraViewLiteExt.aspx" || currentPageName == "PlaybackExt.aspx" || currentPageName == "DevicePageExt.aspx")
            {
                isPageExt = true;
            }
            if (currentPageName == "Dashboard.aspx" || currentPageName == "NoAuth.aspx" || currentPageName == "AccessControlHistoryLog.aspx")
            {
                isPageOnlyLeft = true;
            }
        }
    }
}