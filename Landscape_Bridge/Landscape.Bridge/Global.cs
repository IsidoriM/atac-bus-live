using System;
using System.Web;
using System.Net;
using System.Web.Http;
using System.Threading;
using System.Security.Claims;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.Server
{
    public static class Global
    {
        public static bool      EnableCheckAlive                            { get; set; }
        public static bool      EnableScheduler                             { get; set; }
        public static bool      EnableHistoryClean                          { get; set; }
        public static int       HistoryRetentionDays                        { get; set; }
        public static bool      EnableHistoryBackup                         { get; set; }
        public static bool      DebugMode                                   { get; set; }
        public static int       PmlNetworkStatusAttribID                    { get; set; }
        public static int       PmlOnlineMultiAttribStateID                 { get; set; }
        public static int       PmlOfflineMultiAttribStateID                { get; set; }
        public static int       KeepAliveTimeoutMs                          { get; set; }
        public static int       CheckAliveMs                                { get; set; }
        public static int       CommandAliveMs                              { get; set; }
        public static int       CheckAliveStartDelayMs                      { get; set; }
        public static String    DateFormat                                  { get; set; }
        public static String    PlaybackPath                                { get; set; }
        public static bool      EnableReadOnlyRoleCommands                  { get; set; }
        public static int       StatValueSampleMins                         { get; set; }
        public static bool      EnableStatValue                             { get; set; }
        public static bool      EnableStatClean                             { get; set; }
        public static int       StatCleanMaxMonths                          { get; set; }
        public static bool      EnableCommandUpdateLoop                     { get; set; }
        public static bool      EnableDelayedStatus                         { get; set; }
        public static int       CheckDelayedStatusMs                        { get; set; }
        public static bool      EnableAcsCommandsUpdate                     { get; set; }
        public static int       AcsCommandsUpdateMs                         { get; set; }
        public static int       StatCountSampleMins                         { get; set; }
        public static bool      EnableStatCount                             { get; set; }

        public static bool      CamRecEnable                                { get; set; }
        public static int       CamRecCommandTypeID                         { get; set; }
        public static           List<CamRecState> CamsRecStates             { get; set; }
        public static           List<CamRec> CamsRec                        { get; set; }
        public static bool      EnableLoginActiveDirectory                  { get; set; }
        public static int       DefaultTenantIdSuperAdminActiveDirectory    { get; set; }
        public static bool EnableTokenMobile { get; set; }
        public static bool EnableImport { get; set; }
        public static bool EnableIdentityServer { get; set; }
        public static string IdentityServerURL { get; set; }
        public static int TokenMobileExpirationInHours { get; set; }

        static string GetClaim(ApiController Controller, String Key)
        {
            try
            { 
                var identity = ((System.Security.Claims.ClaimsIdentity)Controller.User.Identity);
                return identity.FindFirst(Key).Value;
            }
            catch(Exception e)
            {   
                return null;
            }
        }

        public static void UpdateClaim(ApiController Controller, String Key, String Value)
        {
            UpdateClaim((ClaimsIdentity)Controller.User.Identity, Key, Value);
        }

        public static void UpdateClaim(ClaimsIdentity identity, String Key, String Value)
        {
            identity.TryRemoveClaim(identity.FindFirst(Key));
            identity.AddClaim(new Claim(Key, Value));
            var authenticationManager = HttpContext.Current.GetOwinContext().Authentication;
            authenticationManager.AuthenticationResponseGrant = new Microsoft.Owin.Security.AuthenticationResponseGrant
                                                                (new ClaimsPrincipal(identity),
                                                                new Microsoft.Owin.Security.AuthenticationProperties() { IsPersistent = true });
        }

        public static bool AllTenantsEnabled(ApiController Controller)
        {
            int roleID = int.Parse(GetClaim(Controller, "OneRoleID"));
            return roleID == (int)Const.UserRoles.Admin || roleID == (int)Const.UserRoles.SystemRole ? true : false;
        }

        public static int GetCurrentUserID(ApiController Controller)
        {
            return int.Parse(GetClaim(Controller, "OneUserID"));
        }

        public static int GetCurrentRoleID(ApiController Controller)
        {
            return int.Parse(GetClaim(Controller, "OneRoleID"));
        }

        public static string GetCurrentClientIP(ApiController Controller)
        {
            return GetClaim(Controller, "OneClientIP");
        }

        public static string GetCurrentSessionID(ApiController Controller)
        {
            return GetClaim(Controller, "OneSessionID");
        }

        public static string GetCurrentUserName(ApiController Controller)
        {
            return GetClaim(Controller, "OneUserName");
        }

        public static string GetCurrentUserGivenName(ApiController Controller)
        {
            return GetClaim(Controller, "OneUserGivenName");
        }

        public static string GetCurrentUserSurname(ApiController Controller)
        {
            return GetClaim(Controller, "OneUserSurname");
        }

        public static void SetCurrentTenantID(ApiController Controller, int TenantID)
        {
            if (TenantID < 1)
                return;

            UpdateClaim(Controller, "OneCurrentTenantID", TenantID.ToString());
        }

        //public static int GetCurrentTenantID(ApiController Controller)
        //{
        //    if (Global.GetCurrentRoleID(Controller) == (int)Const.UserRoles.SystemRole)
        //        return -1; // il ruolo system (PML) può vedere tutti i dispositivi

        //    return int.Parse(GetClaim(Controller, "OneCurrentTenantID"));
        //}
    }

}