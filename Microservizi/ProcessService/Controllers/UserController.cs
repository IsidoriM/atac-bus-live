using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Security;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity;
using System.Linq;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("User")]
    public class UserController : ApiController
    {
        public UserManager<IdentityUser> UserManager { get; private set; }

        public UserController() : this(Startup.UserManagerFactory())
        {

        }
        public UserController(UserManager<IdentityUser> userManager)
        {
            UserManager = userManager;
        }

        [HttpGet, Route("UserGet/{UserID}/{UserRoleID}/{Tenant}/{PageNumber}/{PageSize}/{Username}/{UserGivenName}/{UserSurname}/{CurrUserID}")]
        public HttpResponseMessage UserGet(int UserID, int UserRoleID, int Tenant, int PageNumber, int PageSize, String Username, String UserGivenName, String UserSurname, int CurrUserID)
        {
            try
            {
                List<User> result;
                User_BLL user_bll = new User_BLL();
                result = user_bll.UserGet(CurrUserID, UserID, UserRoleID, null, PageNumber, PageSize, DF.Str(Username), DF.Str(UserGivenName), DF.Str(UserSurname));
                user_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL User.UserGet: " + e.Message, "UserGet", "User", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR User.UserGet: " + e.Message, "UserGet", "User", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("UserUpd")]
        public HttpResponseMessage UserUpd(User Item)
        {
            try
            {
                Int32 result;
                bool PwdChangeRequiredEnabled = false;
                User_BLL user_bll = new User_BLL();
                bool add = Item.UserID == 0;

                // gli admin di tenant possono gestire solo utenti con ruolo Acs Operator
                //if (Item.CurrRoleID == (int)Const.UserRoles.Operator && Item.UserRoleID != (int)Const.UserRoles.AcsOperator)
                //    return Request.CreateErrorResponse(HttpStatusCode.Unauthorized, DF.ErrMsg(-2, ""));

                result = user_bll.UserUpd(Item.CurrUserID, Item, ref PwdChangeRequiredEnabled);

                User user = user_bll.UserGet(-1, result, 0, null, 0, 0, null, null, null)[0];
                AdtClient.Add(add ? AdtAction.ADD : AdtAction.UPD, AdtType.INFO, 0, AdtEntityType.USER, Request, user);
                user_bll.CloseConnection();

                if (PwdChangeRequiredEnabled)
                {
                    // aggiunta gestione password temporanea
                    UserManager.RemovePassword(Item.UserAspNetID);
                    string pas = Membership.GeneratePassword(8, 2);
                    IdentityResult r = UserManager.AddPassword(Item.UserAspNetID, pas);
                    
                    //NOTIFICA DA GESTIRE
                    //Notifier.NotifyUserPwdChangeRequired(Item.UserID, pas);
                }

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
               return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

        [HttpGet, Route("UserDel/{UserID}/{CurrUserID}/{CurrRoleID}")]
        public HttpResponseMessage UserDel(int UserID, int CurrUserID, int CurrRoleID)
        {
            try
            {
                Int32 result;
                User_BLL user_bll = new User_BLL();

                User user = user_bll.UserGet(-1, UserID, 0, null, 0, 0, null, null, null)[0];
                result = user_bll.UserDel(UserID);
                AdtClient.Add(AdtAction.DEL, AdtType.INFO, 0, AdtEntityType.USER, Request, user);

                user_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
               return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

        [HttpGet, Route("UserTelegramGet/{TelegramID}")]
        public HttpResponseMessage UserTelegramGet(string TelegramID)
        {
            try
            {
                List<User> result;
                User_BLL user_bll = new User_BLL();
                result = user_bll.UserGet(-1, 0, 0, null, 0, 0, null, null, null, TelegramID);
                user_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result.FirstOrDefault());
            }
            catch (Exception e)
            {
               return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }


    }
}