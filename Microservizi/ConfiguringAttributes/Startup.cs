using Owin;
using System;
using System.Linq;
using Microsoft.Owin;
using System.Collections.Generic;
using Microsoft.AspNet.SignalR;

using IdentityServer3.AccessTokenValidation;
using System.Security.Claims;
using Landscape.DB.BLL;
using System.Threading;
using Microsoft.AspNet.Identity.EntityFramework;
using Landscape.ConfiguringAttributes.Models;
using Landscape.DB.DML;
using System.Security.Principal;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using Landscape.LogController;

[assembly: OwinStartup(typeof(Landscape.ConfiguringAttributes.Startup))]

namespace Landscape.ConfiguringAttributes
{
    public class FakeCertificateValidator : ICertificateValidator
    {
        public bool Validate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
    }
    public partial class Startup
    {

        private SemaphoreSlim semaphore = new SemaphoreSlim(1);
        //public void Configuration(IAppBuilder app)
        //{
        //    ConfigureAuth(app);
        //    app.MapSignalR(new HubConfiguration() { EnableJSONP = true });
        //}

        public void Configuration(IAppBuilder app)
        {

            if (Global.EnableIdentityServer)
            {
                app.Use(async (context, next) =>
                {
                    //nel caso di chiamata signalr mette un token di acesso che si trova cookie come header 
                    if (context.Request.Path.Value.StartsWith("/signalr/"))
                    {
                        var bearerCookie = context.Request.Cookies.FirstOrDefault(c => c.Key == "access_token");

                        if (!bearerCookie.Equals(new KeyValuePair<string, string>()))
                            context.Request.Headers.Add("Authorization", new string[] { "bearer " + bearerCookie.Value });
                    }

                    await next();
                });
                //necessario per abilitare controllo token di Identity Server
                app.UseIdentityServerBearerTokenAuthentication(
              new IdentityServerBearerTokenAuthenticationOptions
              {
                  Authority = Global.IdentityServerURL,//URL of IdentityServer4
                                                       // ClientId= "ApiLandscape",

                  // TokenProvider = new QueryStringOAuthBearerProvider(),
                  //ValidationMode = ValidationMode.Both,,
                  //FB
                  BackchannelCertificateValidator = new FakeCertificateValidator(),

                  RequiredScopes = new[] { "ApiLandscape", "profile", "email" },
                  //AuthenticationType = "Bearer",

                  //ClientId = "landscapeclient",
                  //ClientSecret = "secretlandscape",

                  NameClaimType = "name",
                  RoleClaimType = "roleLandscape",//The ID defined for ASP.NET Web API

              });

                app.Use(async (context, next) =>
                {

                    if (context.Authentication.User != null && context.Authentication.User.Identity.IsAuthenticated)
                    {
                        var identity = context.Authentication.User.Identities.First();
                        var username = identity.Name;
                        //controllo se arriva una chiamata da PML nel caso inserisce ruolo come System
                        Claim claim = new Claim("scope", "ApiPML");

                        if (identity.HasClaim(claim.Type, claim.Value))
                        {

                            identity.AddClaim(new Claim("roleLandscape", "System"));
                            if (identity.Claims.Any(x => x.Type == "client_id"))
                            {
                                username = identity.Claims.Where(x => x.Type == "client_id").FirstOrDefault().Value;
                            }
                        }

                        //inizio controllo utente per gestire nuovi utenti 
                        bool PwdChangeRequiredEnabled = false;
                        User_BLL user_bll = new User_BLL();

                        await semaphore.WaitAsync();//inserimeto semaforo per impedire la creazione dello stesso utente più volte
                        User OneUser = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, username, null, null).FirstOrDefault();
                        int UserRoleID = GetUserRole();
                        //se utente non esiste si crea uno nuovo
                        if (OneUser == null)
                        {
                            try
                            {
                                var userManager = new UserManager<IdentityUser>(new UserStore<IdentityUser>());
                                IdentityUser NewUser;
                                Role_BLL role_bll = new Role_BLL();
                                string[] names = identity.Claims.Where(x => x.Type == "full_name").First().Value.Split('#');
                                RegisterBindingModel reg = new RegisterBindingModel()
                                {
                                    UserName = identity.Name,
                                    RoleID = UserRoleID,
                                    RoleName = identity.Claims.Where(x => x.Type == "roleLandscape").First().Value,
                                    //GivenName = identity.Claims.Where(x => x.Type == "name").First().Value,
                                    //Surname = identity.Claims.Where(x => x.Type == "family_name").First().Value,
                                    GivenName = names[0],
                                    Surname = names[1],
                                    UserEmail = identity.Claims.Where(x => x.Type == ClaimTypes.Email).First().Value
                                };
                                NewUser = new IdentityUser { UserName = reg.UserName };
                                var CreateResult = await userManager.CreateAsync(NewUser);
                                if (!CreateResult.Succeeded)
                                {
                                    NewUser = await userManager.FindByNameAsync(NewUser.UserName);
                                }
                                userManager.AddToRole(NewUser.Id, reg.RoleName);
                                User userAD = new User();
                                userAD.UserName = reg.UserName;
                                userAD.UserAspNetID = NewUser.Id;
                                userAD.UserRoleID = reg.RoleID;
                                userAD.UserGivenName = reg.GivenName;
                                userAD.UserSurname = reg.Surname;
                                userAD.UserEmail = reg.UserEmail;
                                Config_BLL config_bll = new Config_BLL();
                                //Config config = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY")[0];
                                Config configGroupsSAdmin = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY_GROUPS_SADMIN")[0];
                                Config configGroupsAdmin = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY_GROUPS_ADMIN")[0];
                                Config configGroupsOperator = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY_GROUPS_OPERATOR")[0];
                                Config configDefTenant = config_bll.ConfigGet(0, 0, 0, "ACTIVE_DIRECTORY_GROUPS_DEF_TENANT")[0];
                                if (reg.RoleName == configGroupsOperator.ConfigValue1)
                                {
                                  
                                    config_bll.CloseConnection();
                                    AcsBadgeClassification_BLL AcsBadgeClassification_bll = new AcsBadgeClassification_BLL();
                                    var badgeClasses = AcsBadgeClassification_bll.AcsBadgeClassificationGet(0, 0, null, 0, 0);
                                    AcsBadgeClassification_bll.CloseConnection();
                                    userAD.AcsBadgeClassificationUpd = new int[badgeClasses.Count];
                                    for (int i = 0; i < badgeClasses.Count; i++)
                                    {
                                        userAD.AcsBadgeClassificationUpd[i] = badgeClasses[i].AcsBadgeClassificationID;
                                    }
                                    userAD.TenantsUpd = new int[] { Convert.ToInt32(configDefTenant.ConfigValue1) };
                                    userAD.UserTenantID = Convert.ToInt32(configDefTenant.ConfigValue1);

                                }
                                else
                                {
                                    userAD.AcsBadgeClassificationUpd = new int[0];
                                    userAD.UserTenantID = Global.DefaultTenantIdSuperAdminActiveDirectory;
                                    userAD.TenantsUpd = new int[] { Global.DefaultTenantIdSuperAdminActiveDirectory };
                                }
                                
                                userAD.AuthType = "AD";
                                int UserID = user_bll.UserUpd(-1, userAD, ref PwdChangeRequiredEnabled);
                                OneUser = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, username, null, null).FirstOrDefault();
                            }
                            catch (Exception ex)
                            {
                                Log.WriteError("ERROR insert user by LDA: " + ex.Message + ex.StackTrace, "Configuration", "Startup", "Landscape.ConfiguringAttributes", ex);
                            }
                        }
                        //se utente esiste ma ha un ruolo diverso da quello indicato cambio ruolo
                        else if (UserRoleID != OneUser.UserRoleID)
                        {

                            OneUser.UserRoleID = UserRoleID;
                            user_bll.UserUpd(OneUser.UserID, OneUser, ref PwdChangeRequiredEnabled);
                        }
                        semaphore.Release();
                        user_bll.CloseConnection();
                        identity.AddClaim(new Claim("OneUserID", OneUser.UserID.ToString()));
                        identity.AddClaim(new Claim("OneRoleID", OneUser.UserRoleID.ToString()));
                        if (!context.Request.Headers.Any(c => c.Key == "activeTenantID"))
                        {
                            identity.AddClaim(new Claim("OneCurrentTenantID", OneUser.UserTenantID.ToString()));
                        }
                        else
                        {
                            var tenantId = context.Request.Headers.FirstOrDefault(c => c.Key == "activeTenantID").Value;
                            identity.AddClaim(new Claim("OneCurrentTenantID", tenantId.Last()));
                        }
                        System.Threading.Thread.CurrentPrincipal = new GenericPrincipal(
                                                                  new GenericIdentity(OneUser.UserID.ToString()),
                                                                  new string[] { });
                    }
                    await next();
                });
            }
            else ConfigureAuth(app);

            app.MapSignalR(new HubConfiguration() { EnableJSONP = true, EnableDetailedErrors = true });



        }
        private int GetUserRole()
        {
            if (Thread.CurrentPrincipal.IsInRole("Admin")) return 1;
            if (Thread.CurrentPrincipal.IsInRole("Operator")) return 2;
            if (Thread.CurrentPrincipal.IsInRole("ReadOnly")) return 3;
            if (Thread.CurrentPrincipal.IsInRole("System")) return 4;
            if (Thread.CurrentPrincipal.IsInRole("Technician")) return 5;
            if (Thread.CurrentPrincipal.IsInRole("AcsOperator")) return 6;
            return -1;
        }
    }
}
