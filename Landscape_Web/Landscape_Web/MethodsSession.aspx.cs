using System;
using System.Web;
using System.Linq;
using Newtonsoft.Json;
using System.Web.Services;
using System.Web.SessionState;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.Web
{
    public partial class MethodsSession : System.Web.UI.Page
    {
        const String RetOK = "ok";
        const String RetExpired = "expired";
        const String RetError = "error";

        protected static bool SessionExpired(HttpSessionState Session)
        {
            return Session["VARS"] == null;
        }

        [WebMethod]
        public static String UserChangeMyPwd(String ClientID, String OldKey, String Key)
        {
            try
            {
                if (SessionExpired(HttpContext.Current.Session))
                    return RetExpired;

                return  Glb.Api(ClientID).
                        ChangeMyPassword(OldKey, Key).
                        Result.ToString();
            }
            catch (Exception e)
            {
                return e.InnerException.Message;
            }
        }

        [WebMethod]
        public static String GetSessionVariables()
        {
            try
            {
                if (SessionExpired(HttpContext.Current.Session))
                    return RetExpired;

                
                return JsonConvert.SerializeObject((SessionVariables)HttpContext.Current.Session["VARS"]);
            }
            catch
            {
                return RetError;
            }
        }

        [WebMethod]
        public static String SetCurrentSiteID(int SiteID)
        {
            try
            {
                if (SessionExpired(HttpContext.Current.Session))
                    return RetExpired;

                ((SessionVariables)HttpContext.Current.Session["VARS"]).SiteID = SiteID;
                return RetOK;
            }
            catch
            {
                return RetError;
            }
        }

        [WebMethod]
        public static String SetCurrentTenant(int TenantID)
        {
            try
            {
                if (SessionExpired(HttpContext.Current.Session))
                    return RetExpired;

                var ClientID = ((SessionVariables)HttpContext.Current.Session["VARS"]).ClientID;
                var res= Glb.Api(ClientID).GetInt("Account", "SetCurrentTenant", ""+TenantID).Result;

                Glb.Api(ClientID).Client.DefaultRequestHeaders.Remove("activeTenantID");
                Glb.Api(ClientID).Client.DefaultRequestHeaders.Add("activeTenantID", TenantID.ToString());
                if (res!=TenantID)
                    return RetError;

                ((SessionVariables)HttpContext.Current.Session["VARS"]).TenantID = TenantID;
                return RetOK;
            }
            catch
            {
                return RetError;
            }
        }

        [WebMethod]
        public static String SetCurrentSiteInfo(SiteInfo Info)
        {
            try
            {
                if (SessionExpired(HttpContext.Current.Session))
                    return RetExpired;

                ((SessionVariables)HttpContext.Current.Session["VARS"]).SiteInfo = Info;

                return RetOK;
            }
            catch
            {
                return RetError;
            }
        }

        [WebMethod]
        public static String UpdateUserInfo()
        {
            try
            {
                if (SessionExpired(HttpContext.Current.Session))
                    return RetExpired;

                var ClientID = ((SessionVariables)HttpContext.Current.Session["VARS"]).ClientID;
                var privateIP = ((SessionVariables)HttpContext.Current.Session["VARS"]).PrivateIP;

                Client.UserInfoViewModel UserInfo = Glb.Api(ClientID).GetUserInfo().Result;

                SessionVariables Vars =
                    new SessionVariables(UserInfo.UserID,
                                            UserInfo.UserName,
                                            UserInfo.UserGivenName,
                                            UserInfo.UserSurname,
                                            UserInfo.RoleID,
                                            UserInfo.RoleName,
                                            ((SessionVariables)HttpContext.Current.Session["VARS"]).SiteID,
                                            new SiteInfo(),
                                            ClientID,
                                            UserInfo.CommandsEnabled,
                                            UserInfo.MaskPrivacy,
                                            UserInfo.PwdChangeRequired,
                                            UserInfo.TenantID,
                                            UserInfo.Tenants,
                                            UserInfo.VrReception,
                                            UserInfo.PrivateIP,
                                            UserInfo.SecurityView);

                HttpContext.Current.Session["VARS"] = Vars;

                return RetOK;
            }
            catch
            {
                return RetError;
            }
        }

        [WebMethod]
        public static String SetTemp(String Data)
        {
            try
            {
                if (SessionExpired(HttpContext.Current.Session))
                    return RetExpired;

                ((SessionVariables)HttpContext.Current.Session["VARS"]).Temp = Data;
                return RetOK;
            }
            catch
            {
                return RetError;
            }
        }

        //[WebMethod]
        //public static String CheckUnlock(String p)
        //{
        //    try
        //    {
        //        if (SessionExpired(HttpContext.Current.Session))
        //            return RetExpired;

        //        if (((SessionVariables)HttpContext.Current.Session["VARS"]).MD5 == Glb.GetMD5(p))
        //            return RetOK;
        //        else
        //            return RetError;
        //    }
        //    catch
        //    {
        //        return RetError;
        //    }
        //}

        [WebMethod]
        public static String Unlock(String U, String P)
        {

            try{

                String ClientID = Glb.Login(new Uri(Properties.Settings.Default.ServerUrl),
                                            U,
                                            P,
                                            HttpContext.Current.Session);

                if (ClientID!="")
                {
                    Client.UserInfoViewModel UserInfo = Glb.Api(ClientID).GetUserInfo().Result;

                    SessionVariables Vars =
                        new SessionVariables(   UserInfo.UserID,
                                                U,
                                                UserInfo.UserGivenName,
                                                UserInfo.UserSurname,
                                                UserInfo.RoleID,
                                                UserInfo.RoleName,
                                                -1,
                                                new SiteInfo(),
                                                ClientID,
                                                UserInfo.CommandsEnabled,
                                                UserInfo.MaskPrivacy,
                                                UserInfo.PwdChangeRequired,
                                                UserInfo.TenantID,
                                                UserInfo.Tenants,
                                                UserInfo.VrReception,
                                                UserInfo.PrivateIP,
                                                UserInfo.SecurityView);

                    HttpContext.Current.Session["VARS"] = Vars;

                    return ClientID;
                }
                else
                {
                    return RetError; // access denied
                }
            }
            catch (Exception ex)
            {
                return RetError; //server error
            }
        }

        [WebMethod]
        public static String GetIcons(String ClientID)
        {
            try
            {
               if (SessionExpired(HttpContext.Current.Session))
                    return RetExpired;

                //HttpContext.Current.Session["ICONS"] = JsonConvert.SerializeObject(
                //            Glb.Api(ClientID).
                //            GetList("Icon", "IconGet", "0/0/0/NULL").Result.
                //            ToObject<List<Icon>>().ToDictionary(s => s.IconID)
                //        );

                return JsonConvert.SerializeObject(
                            Glb.Api(ClientID).
                            GetList("Icon", "IconGet", "0/1/0/0/NULL").Result.
                            ToObject<List<Icon>>().ToDictionary(s => s.IconID)
                        );
            }
            catch
            {
                return RetError;
            }
        }
    }

    
}