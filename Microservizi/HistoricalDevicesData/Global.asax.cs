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
using Landscape.LogController;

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
            Utils.UpdatePropertiesFromEnv(ConfigurationManager.AppSettings);
            ONE_Config.ConnectionString = ConfigurationManager.AppSettings["DBConnectionString"];

            Global.DebugMode = bool.Parse(ConfigurationManager.AppSettings["DebugMode"]);




            Global.HistoryRetentionDays = int.Parse(ConfigurationManager.AppSettings["HistoryRetentionDays"]);

            Global.PmlNetworkStatusAttribID = int.Parse(ConfigurationManager.AppSettings["PmlNetworkStatusAttribID"]);
            Global.PmlOnlineMultiAttribStateID = int.Parse(ConfigurationManager.AppSettings["PmlOnlineMultiAttribStateID"]);
            Global.PmlOfflineMultiAttribStateID = int.Parse(ConfigurationManager.AppSettings["PmlOfflineMultiAttribStateID"]);
            Global.DateFormat = ConfigurationManager.AppSettings["DateFormat"];
            Global.PlaybackPath = ConfigurationManager.AppSettings["PlaybackPath"];
            Global.EnableReadOnlyRoleCommands = bool.Parse(ConfigurationManager.AppSettings["EnableReadOnlyRoleCommands"]);
            Global.StatValueSampleMins = int.Parse(ConfigurationManager.AppSettings["StatValueSampleMins"]);
            Global.EnableStatClean = bool.Parse(ConfigurationManager.AppSettings["EnableStatClean"]);
            Global.StatCleanMaxMonths = int.Parse(ConfigurationManager.AppSettings["StatCleanMaxMonths"]);
            Global.EnableCommandUpdateLoop = bool.Parse(ConfigurationManager.AppSettings["EnableCommandUpdateLoop"]);
            Global.AcsCommandsUpdateMs = int.Parse(ConfigurationManager.AppSettings["AcsCommandsUpdateMs"]);
            Global.StatCountSampleMins = int.Parse(ConfigurationManager.AppSettings["StatCountSampleMins"]);
            Global.EnableLoginActiveDirectory = bool.Parse(ConfigurationManager.AppSettings["EnableLoginActiveDirectory"]);
            Global.DefaultTenantIdSuperAdminActiveDirectory = int.Parse(ConfigurationManager.AppSettings["DefaultTenantSuperAdminActiveDirectory"]);
            Global.EnableIdentityServer = bool.Parse(ConfigurationManager.AppSettings["EnableIdentityServer"]);
            Global.IdentityServerURL = ConfigurationManager.AppSettings["IdentityServerURL"];
            Global.EnableTokenMobile = bool.Parse(ConfigurationManager.AppSettings["EnableTokenMobile"]);
            Global.TokenMobileExpirationInHours = int.Parse(ConfigurationManager.AppSettings["TokenMobileExpirationInHours"]);
            Global.EnableImport = bool.Parse(ConfigurationManager.AppSettings["EnableImport"]);
            Global.KeepAliveTimeoutMs = int.Parse(ConfigurationManager.AppSettings["KeepAliveTimeoutMs"]);

            // --- Configurazioni disattivate dei task disattivati ---
            //Global.EnableScheduler = bool.Parse(ConfigurationManager.AppSettings["EnableScheduler"]);
            //Global.EnableHistoryClean = bool.Parse(ConfigurationManager.AppSettings["EnableHistoryClean"]);
            //Global.EnableHistoryBackup = bool.Parse(ConfigurationManager.AppSettings["EnableHistoryBackup"]);
            //Global.EnableStatValue = bool.Parse(ConfigurationManager.AppSettings["EnableStatValue"]);
            //Global.EnableCheckAlive = bool.Parse(ConfigurationManager.AppSettings["EnableCheckAlive"]);
            //Global.EnableAcsCommandsUpdate = bool.Parse(ConfigurationManager.AppSettings["EnableAcsCommandsUpdate"]);
            //Global.EnableStatCount = bool.Parse(ConfigurationManager.AppSettings["EnableStatCount"]);
            //Global.CheckAliveMs = int.Parse(ConfigurationManager.AppSettings["CheckAliveMs"]);
            //Global.CheckAliveStartDelayMs = int.Parse(ConfigurationManager.AppSettings["CheckAliveStartDelayMs"]);
            //Global.CommandAliveMs = int.Parse(ConfigurationManager.AppSettings["CommandAliveMs"]);
            //Global.EnableDelayedStatus = bool.Parse(ConfigurationManager.AppSettings["EnableDelayedStatus"]);
            //Global.CheckDelayedStatusMs = int.Parse(ConfigurationManager.AppSettings["CheckDelayedStatusMs"]);
            //Global.CamRecEnable = bool.Parse(ConfigurationManager.AppSettings["CamRecEnable"]);
            //Global.CamRecCommandTypeID = int.Parse(ConfigurationManager.AppSettings["CamRecCommandTypeID"]);

            // --- Task disattivati ---

            //if (Global.CamRecEnable)
            //{
            //    CamRecState_BLL camState_bll = new CamRecState_BLL();
            //    Global.CamsRecStates = camState_bll.CamRecStateGet();
            //    camState_bll.CloseConnection();

            //    CamRec_BLL cam_bll = new CamRec_BLL();
            //    Global.CamsRec = cam_bll.CamRecGet();
            //    cam_bll.CloseConnection();
            //}

            //if (Global.EnableCheckAlive)
            //    PMLStatus.Start();

            //if (Global.EnableDelayedStatus)
            //    DelayedStatus.Start();

            //if (Global.CommandAliveMs > 0)
            //    KeepAliveCommand.Start();


            //if (Global.EnableScheduler)
            //    Scheduler.Start();

            //if (Global.EnableHistoryClean || Global.EnableHistoryBackup)
            //    StatusHistoryBackup.Start();

            //if (Global.EnableStatValue)
            //    StatsValue.Start();

            //if (Global.EnableAcsCommandsUpdate)
            //    AcsCommandsUpdate.Start();

            //if (Global.EnableStatCount)
            //    StatsCount.Start();

            //StreamClean.Start();

            //NotifierLib.UpdateConfig();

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

            Log.WriteInfo("Landscape HistoricalDevicesData Server STARTED.", "Application_Start()", "Global.asax.cs", "Landscape.HistoricalDevicesData");
        }
    }
}
