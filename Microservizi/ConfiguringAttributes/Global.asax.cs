using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.SessionState;

using Landscape.ConfiguringAttributes.Controllers;
using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ConfiguringAttributes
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
            ONE_Config.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString;
            
            Global.DebugMode = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["DebugMode"]);
            Global.EnableCheckAlive = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableCheckAlive"]);
            Global.EnableScheduler = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableScheduler"]);

            Global.EnableHistoryClean = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableHistoryClean"]);
            Global.HistoryRetentionDays = int.Parse(System.Configuration.ConfigurationManager.AppSettings["HistoryRetentionDays"]);
            Global.EnableHistoryBackup = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableHistoryBackup"]);

            Global.PmlNetworkStatusAttribID = int.Parse(System.Configuration.ConfigurationManager.AppSettings["PmlNetworkStatusAttribID"]);
            Global.PmlOnlineMultiAttribStateID = int.Parse(System.Configuration.ConfigurationManager.AppSettings["PmlOnlineMultiAttribStateID"]);
            Global.PmlOfflineMultiAttribStateID = int.Parse(System.Configuration.ConfigurationManager.AppSettings["PmlOfflineMultiAttribStateID"]);
            Global.KeepAliveTimeoutMs = int.Parse(System.Configuration.ConfigurationManager.AppSettings["KeepAliveTimeoutMs"]);
            Global.CheckAliveMs = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CheckAliveMs"]);
            Global.CheckAliveStartDelayMs = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CheckAliveStartDelayMs"]);
            Global.CommandAliveMs = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CommandAliveMs"]);
            Global.DateFormat = System.Configuration.ConfigurationManager.AppSettings["DateFormat"];
            Global.PlaybackPath = System.Configuration.ConfigurationManager.AppSettings["PlaybackPath"];
            Global.EnableReadOnlyRoleCommands = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableReadOnlyRoleCommands"]);
            Global.StatValueSampleMins = int.Parse(System.Configuration.ConfigurationManager.AppSettings["StatValueSampleMins"]);
            Global.EnableStatValue = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableStatValue"]);
            Global.EnableStatClean = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableStatClean"]);
            Global.StatCleanMaxMonths = int.Parse(System.Configuration.ConfigurationManager.AppSettings["StatCleanMaxMonths"]);
            Global.EnableCommandUpdateLoop = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableCommandUpdateLoop"]);
            Global.EnableDelayedStatus = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableDelayedStatus"]);
            Global.CheckDelayedStatusMs = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CheckDelayedStatusMs"]);

            Global.EnableAcsCommandsUpdate = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableAcsCommandsUpdate"]);
            Global.AcsCommandsUpdateMs = int.Parse(System.Configuration.ConfigurationManager.AppSettings["AcsCommandsUpdateMs"]);

            Global.StatCountSampleMins = int.Parse(System.Configuration.ConfigurationManager.AppSettings["StatCountSampleMins"]);
            Global.EnableStatCount = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableStatCount"]);

            Global.CamRecEnable = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["CamRecEnable"]);
            Global.CamRecCommandTypeID = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CamRecCommandTypeID"]);

            Global.EnableLoginActiveDirectory = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableLoginActiveDirectory"]);
            Global.DefaultTenantIdSuperAdminActiveDirectory = int.Parse(System.Configuration.ConfigurationManager.AppSettings["DefaultTenantSuperAdminActiveDirectory"]);
            Global.EnableIdentityServer = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableIdentityServer"]);
            Global.IdentityServerURL = System.Configuration.ConfigurationManager.AppSettings["IdentityServerURL"];
            Global.EnableTokenMobile = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableTokenMobile"]);
            Global.TokenMobileExpirationInHours = int.Parse(System.Configuration.ConfigurationManager.AppSettings["TokenMobileExpirationInHours"]);
            Global.EnableImport = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableImport"]);
            if (Global.CamRecEnable)
            {
                CamRecState_BLL camState_bll = new CamRecState_BLL();
                Global.CamsRecStates = camState_bll.CamRecStateGet();
                camState_bll.CloseConnection();

                CamRec_BLL cam_bll = new CamRec_BLL();
                Global.CamsRec = cam_bll.CamRecGet();
                cam_bll.CloseConnection();
            }

            if (Global.EnableCheckAlive)
                PMLStatus.Start();

            if (Global.EnableScheduler)
                Scheduler.Start();

            if (Global.EnableHistoryClean || Global.EnableHistoryBackup)
                StatusHistoryBackup.Start();

            if (Global.EnableStatValue)
                StatsValue.Start();

            if (Global.EnableDelayedStatus)
                DelayedStatus.Start();

            if (Global.EnableAcsCommandsUpdate)
               AcsCommandsUpdate.Start();

            if (Global.EnableStatCount)
                StatsCount.Start();

            if (Global.CommandAliveMs > 0)
                KeepAliveCommand.Start();

            StreamClean.Start();

            NotifierLib.UpdateConfig();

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

            Log.WriteInfo("Landscape ConfiguringAttributes Server STARTED.", "Application_Start()", "Global.asax.cs", "Landscape.ConfiguringAttributes");
        }
    }
}
