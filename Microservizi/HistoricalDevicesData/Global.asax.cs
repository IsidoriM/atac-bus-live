using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.SessionState;
using System.Configuration;

using Landscape.HistoricalDevicesData.Controllers;
using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;


namespace Landscape.HistoricalDevicesData
{
    public class WebApiApplication : System.Web.HttpApplication
    {

        public override void Init()
        {
            this.PostAuthenticateRequest += MvcApplication_PostAuthenticateRequest;
            base.Init();
        }

        void MvcApplication_PostAuthenticateRequest(object sender, EventArgs e)
        {
            System.Web.HttpContext.Current.SetSessionStateBehavior(SessionStateBehavior.Required);
        }

        protected void Application_Start()
        {
            AdtClient.Init(ConfigurationManager.AppSettings["LogUrl"]);
            Utils.UpdatePropertiesFromEnv(ConfigurationManager.AppSettings);
            ONE_Config.ConnectionString = ConfigurationManager.AppSettings["DBConnectionString"];

            Global.DebugMode = bool.Parse(ConfigurationManager.AppSettings["DebugMode"]);
            Global.PmlNetworkStatusAttribID = int.Parse(ConfigurationManager.AppSettings["PmlNetworkStatusAttribID"]);
            Global.PmlOnlineMultiAttribStateID = int.Parse(ConfigurationManager.AppSettings["PmlOnlineMultiAttribStateID"]);
            Global.PmlOfflineMultiAttribStateID = int.Parse(ConfigurationManager.AppSettings["PmlOfflineMultiAttribStateID"]);
            Global.DateFormat = ConfigurationManager.AppSettings["DateFormat"];
            Global.PlaybackPath = ConfigurationManager.AppSettings["PlaybackPath"];
            Global.EnableReadOnlyRoleCommands = bool.Parse(ConfigurationManager.AppSettings["EnableReadOnlyRoleCommands"]);
            Global.EnableLoginActiveDirectory = bool.Parse(ConfigurationManager.AppSettings["EnableLoginActiveDirectory"]);
            Global.DefaultTenantIdSuperAdminActiveDirectory = int.Parse(ConfigurationManager.AppSettings["DefaultTenantSuperAdminActiveDirectory"]);
            Global.EnableIdentityServer = bool.Parse(ConfigurationManager.AppSettings["EnableIdentityServer"]);
            Global.IdentityServerURL = ConfigurationManager.AppSettings["IdentityServerURL"];
            Global.EnableTokenMobile = bool.Parse(ConfigurationManager.AppSettings["EnableTokenMobile"]);
            Global.TokenMobileExpirationInHours = int.Parse(ConfigurationManager.AppSettings["TokenMobileExpirationInHours"]);
            Global.EnableImport = bool.Parse(ConfigurationManager.AppSettings["EnableImport"]);

            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            var json = GlobalConfiguration.Configuration.Formatters.JsonFormatter;
            json.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Include;

            System.Threading.ThreadPool.SetMinThreads(100, 100);

            //UpdateTimer = new ThreadTimer(60000);
            //UpdateTimer.Elapsed += UpdateTimer_Elapsed;
            //UpdateTimer.Start();
            //UpdateTimer_Elapsed(null, null);

            //Log.WriteInfo("Landscape HistoricalDevicesData Server STARTED.", "Application_Start()", "Global.asax.cs", "Landscape.HistoricalDevicesData");
        }
    }
}
