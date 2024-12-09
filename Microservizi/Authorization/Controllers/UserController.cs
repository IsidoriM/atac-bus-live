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
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity;
using System.Linq;
using CallingClasses;

namespace Landscape.Authorization.Controllers
{
	[RoutePrefix("User")]
	public class UserController : ApiController
	{
		public UserManager<IdentityUser> UserManager { get; private set; }
		public UserController() : this(Startup.UserManagerFactory()){
			
			}
		public UserController(UserManager<IdentityUser> userManager)
		{
			UserManager = userManager;
		}

        [HttpGet, Route("UserGet/{UserID}/{GlobalUserID}/{UserRoleID}/{Tenant}/{PageNumber}/{PageSize}/{Username}/{UserGivenName}/{UserSurname}/{TenantID}")]
        public HttpResponseMessage UserGet(int UserID, int GlobalUserID, int UserRoleID, int Tenant, int PageNumber, int PageSize, String Username, String UserGivenName, String UserSurname, int TenantID)
        {
            try
            {
                List<User> result;
                User_BLL user_bll = new User_BLL();
                result = user_bll.UserGet(UserID, GlobalUserID, UserRoleID, Tenant == 0 ? Tenant : TenantID, null, PageNumber, PageSize, DF.Str(Username), DF.Str(UserGivenName), DF.Str(UserSurname));
                user_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL User.UserGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR User.UserGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

		[HttpPost, Route("UserUpd")]
		public HttpResponseMessage UserUpd(user Item)
		{
			try
			{
				Int32 result;
                bool PwdChangeRequiredEnabled = false;
                User_BLL user_bll = new User_BLL();

                // gli admin di tenant possono gestire solo utenti con ruolo Acs Operator
                if (Item.RoleID == (int)Const.UserRoles.Operator && Item.item.UserRoleID != (int)Const.UserRoles.AcsOperator)
                    return Request.CreateErrorResponse(HttpStatusCode.Unauthorized, DF.ErrMsg(-2, ""));

                LoggerOperator lo = new LoggerOperator(
                    Item.UserID!=0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                    LoggerOperator.Entity.USER,
                    Item.UserID, Item.RoleID, Item.TenantID,
					user_bll);
                if (Item.UserID!=0) lo.SetOldValue(Item.UserID);

                result = user_bll.UserUpd(Item.UserID, Item.item, ref PwdChangeRequiredEnabled);

				lo.SetNewValue(result);
				lo.StoreLog();

				user_bll.CloseConnection();

				if (PwdChangeRequiredEnabled) {
					//RDD aggiunta gestione password temporanea
					UserManager.RemovePassword(Item.item.UserAspNetID);
					string pas = Membership.GeneratePassword(8, 2);
					IdentityResult r = UserManager.AddPassword(Item.item.UserAspNetID, pas);
					Notifier.NotifyUserPwdChangeRequired(Item.UserID, pas);
				}

				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL User.UserUpd: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR User.UserUpd: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpGet, Route("UserDel/{UserID}/{GlobalUserID}/{RoleID}/{TenantID}")]
		public HttpResponseMessage UserDel(int UserID, int GlobalUserID, int RoleID, int TenantID)
		{
			try
			{
				Int32 result;
				User_BLL user_bll = new User_BLL();

				LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
					LoggerOperator.Entity.USER,
					GlobalUserID, RoleID, TenantID,
					user_bll); lo.SetOldValue(UserID);

				result = user_bll.UserDel(UserID);

				lo.StoreLog();

				user_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL User.UserDel: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR User.UserDel: " + e.Message);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("UserTelegramGet/{TelegramID}")]
        public HttpResponseMessage UserTelegramGet(string TelegramID)
        {
            try
            {
                List<User> result;
                User_BLL user_bll = new User_BLL();
                result = user_bll.UserGet(-1, 0, 0, 0, null, 0, 0, null, null, null, TelegramID);
                user_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result.FirstOrDefault());
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL User.UserGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR User.UserGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }


    }
}