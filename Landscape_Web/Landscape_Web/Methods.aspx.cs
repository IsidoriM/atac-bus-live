using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Landscape.Web
{
    public partial class Methods : System.Web.UI.Page
    {
        const String RetOK = "ok";
        const String RetExpired = "expired";
        const String RetError = "error";


        [WebMethod(EnableSession = false)]
        public static String GetObj(String ClientID, String Model, String Method, String Parameters)
        {
            try
            {
                var rtn = Glb.Api(ClientID).
                        GetObj(Model, Method, Parameters).
                        Result;
                if (rtn != null)
                    return rtn.ToString();
                else
                    return RetError;
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String GetObjObj(String ClientID, String Model, String Method, Object Parameters)
        {
            try
            {
                var rtn = Glb.Api(ClientID).
                        GetObj(Model, Method, Parameters).
                        Result;
                if (rtn != null)
                    return rtn.ToString();
                else
                    return RetError;
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String GetList(String ClientID, String Model, String Method, String Parameters)
        {
            try
            {
                var rtn = Glb.Api(ClientID).
                        GetList(Model, Method, Parameters).
                        Result;
                if (rtn != null)
                    return rtn.ToString();
                else
                    return RetError;
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String GetListObj(String ClientID, String Model, String Method, Object Parameters)
        {
            try
            {
                var rtn = Glb.Api(ClientID).
                        GetList(Model, Method, Parameters).
                        Result;
                if (rtn != null)
                    return rtn.ToString();
                else
                    return RetError;
            }
            catch (Exception)
            {
                return RetError;
            }
        }


        [WebMethod(EnableSession = false)]
        public static String GetStringObj(String ClientID, String Model, String Method, Object Parameters)
        {
            try
            {
                var rtn = Glb.Api(ClientID).
                        GetString(Model, Method, Parameters).
                        Result;
                if (rtn != null)
                    return rtn.ToString();
                else
                    return RetError;
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String GetString(String ClientID, String Model, String Method, String Parameters)
        {
            try
            {
                var rtn = Glb.Api(ClientID).
                        GetString(Model, Method, Parameters).
                        Result;
                if (rtn != null)
                    return rtn.ToString();
                else return RetError;
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String GetDateTime(String ClientID, String Model, String Method, String Parameters)
        {
            try
            {
                if (!Glb.ClientAlive(ClientID))
                    return RetExpired;

                var rtn = Glb.Api(ClientID).
                        GetDateTime(Model, Method, Parameters).Result;
                if (rtn != null)
                    return rtn.ToString("yyyy-MM-dd HH:mm:ss");
                else
                    return RetError;
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String GetServerTime(String ClientID, String Model, String Method, String Parameters)
        {
            try
            {
                if (!Glb.ClientAlive(ClientID))
                    return RetExpired;

                return Convert.ToInt64(Glb.Api(ClientID).
                        GetServerTime(Model, Method, Parameters).Result.ToUniversalTime().Subtract(
                            new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds).ToString();
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String GetInt(String ClientID, String Model, String Method, String Parameters)
        {
            try
            {
                return Glb.Api(ClientID).
                         GetInt(Model, Method, Parameters).
                         Result.ToString();
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String GetIntObj(String ClientID, String Model, String Method, Object Parameters)
        {
            try
            {
                return Glb.Api(ClientID).
                        GetInt(Model, Method, Parameters).
                        Result.ToString();
            }
            catch (Exception)
            {
                return RetError;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String UserAdd(String ClientID, String UserName, String GivenName, String Surname, String FiscalCode,
                                       String Email, String Email2, String Phone, String Phone2, String Company, String Notes,
                                       int RoleID, int TenantID, int[] UserTenants, int[] UserBadgeClasses, bool UserMaskPrivacy, bool UserPwdChangeRequired, String Key,
                                       DateTime? UserExpireDate, string UserNotifyEmail, string UserNotifySms, bool UserNotifyEmailOn, bool UserNotifySmsOn, string UserNotifyTelegram, bool UserNotifyTelegramOn,
                                       bool UserVirtualReception)
        {
            try
            {
                String RoleName = Glb.AspNetRoleName(RoleID);

                return Glb.Api(ClientID).
                        Register(UserName, GivenName, Surname, FiscalCode,
                                    Email, Email2, Phone, Phone2, Company, Notes,
                                    RoleID, RoleName, TenantID, UserTenants, UserBadgeClasses, UserMaskPrivacy, UserPwdChangeRequired, Key, UserExpireDate,
                                    UserNotifyEmail, UserNotifySms, UserNotifyEmailOn, UserNotifySmsOn, UserNotifyTelegram, UserNotifyTelegramOn, UserVirtualReception).
                        Result.ToString();
            }
            catch (Exception e)
            {
                return e.InnerException.Message;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String UserChangePwd(String ClientID, String UsId, String Key)
        {
            try
            {
                return Glb.Api(ClientID).
                        ChangePassword(UsId, Key).
                        Result.ToString();

            }
            catch (Exception e)
            {
                return e.InnerException.Message;
            }
        }

        [WebMethod(EnableSession = false)]
        public static String UserChangeRole(String ClientID, String Username, int RoleIDNow, int RoleIDNew)
        {
            try
            {
                return Glb.Api(ClientID).
                        ChangeRole(Username, Glb.AspNetRoleName(RoleIDNow), Glb.AspNetRoleName(RoleIDNew)).
                        Result.ToString();
            }
            catch (Exception)
            {
                return RetError;
            }
        }
    }
}