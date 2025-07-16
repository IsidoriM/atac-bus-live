using Landscape.DB.BLL;
using Landscape.DB.DML;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace Landscape.Bridge.Helpers
{
    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            //var user = actionContext.RequestContext.Principal as ClaimsPrincipal;
            //string controller = actionContext.ControllerContext.ControllerDescriptor.ControllerName;
            //string action = actionContext.ActionDescriptor.ActionName;
            //string httpMethod = actionContext.Request.Method.Method.ToUpper();

            //if (!user.Identity.IsAuthenticated)
            //    return false;

            //var userIdClaim = user.Claims.FirstOrDefault(c => c.Type == "OneUserID");
            //if (userIdClaim == null)
            //    return false;

            //if (!int.TryParse(userIdClaim.Value, out int userId))
            //    return false;

            //// Check for AuthFunction-based authorization for POST/PUT operations
            //if (httpMethod == "POST" || httpMethod == "PUT")
            //{
            //    if (CheckAuthFunctionPermissionForInsertUpdate(userId, action, actionContext))
            //        return true;
            //}

            //List<AuthFunctionEntity> requiredFunctions = GetRequiredFunctions(controller, action);

            //if (!requiredFunctions.Any())
            //    return false;

            //string targetController = controller + "Controller.cs";
            //bool isAuthorized = requiredFunctions.Any(af =>
            //    af.AuthEntityName.Equals(targetController, StringComparison.OrdinalIgnoreCase) &&
            //    af.AuthFunctionName.Equals(action, StringComparison.OrdinalIgnoreCase));

            //return isAuthorized;

            return true;
        }

        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
        {
            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
        }

        private bool CheckAuthFunctionPermissionForInsertUpdate(int userId, string action, HttpActionContext actionContext)
        {
            try
            {
                // Get user's AuthFunctions with AuthFunctionTypeID = 1 (Web Api)
                var userAuthFunctions = GetUserAuthFunctions(userId, 1);

                bool isAddOperation = IsAddOperation(actionContext);
                string suffix = isAddOperation ? "$ADD" : "$UPD";

                string requiredAuthFunction = action + suffix;

                return userAuthFunctions.Any(af =>
                    af.AuthFunctionName.Equals(requiredAuthFunction, StringComparison.OrdinalIgnoreCase));

                // verifica payload
            }
            catch (Exception)
            {
                // TODO: Log
                return false;
            }
        }

        private bool IsAddOperation(HttpActionContext actionContext)
        {
            try
            {
                string requestBody = GetRequestBody(actionContext.Request);

                if (string.IsNullOrEmpty(requestBody))
                    return true;

                var json = JObject.Parse(requestBody);
                var idFields = new[] { "id", "Id", "ID" };

                foreach (var field in idFields)
                {
                    var idToken = json[field];
                    if (idToken != null)
                    {
                        if (int.TryParse(idToken.ToString(), out int id))
                        {
                            return id == 0;
                        }
                    }
                }

                return true;
            }
            catch (Exception)
            {
                return true;
            }
        }

        private string GetRequestBody(HttpRequestMessage request)
        {
            try
            {
                if (request.Content == null)
                    return string.Empty;

                var task = request.Content.ReadAsStringAsync();
                task.Wait();
                return task.Result;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private List<AuthUserFunction> GetUserAuthFunctions(int userId, int authEntityTypeId)
        {
            var authFunctions = new List<AuthUserFunction>();

            try
            {
                Role_BLL role_bll = new Role_BLL();
                authFunctions = role_bll.AuthUserFunctionsGet(userId, authEntityTypeId);
                role_bll.CloseConnection();
            }
            catch (Exception)
            {
                // TODO: Log
            }

            return authFunctions;
        }

        private List<AuthFunctionEntity> GetRequiredFunctions(string controller, string action)
        {
            var retList = new List<AuthFunctionEntity>();
            try
            {
                var userIdClaim = ((ClaimsPrincipal)System.Web.HttpContext.Current.User).Claims.FirstOrDefault(c => c.Type == "OneUserID");
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    User_BLL user_bll = new User_BLL();
                    User user = user_bll.UserGet(-1, userId, 0, null, 0, 0, null, null, null).FirstOrDefault();
                    user_bll.CloseConnection();

                    if (user != null)
                    {
                        Role_BLL role_bll = new Role_BLL();
                        retList = GetDefaultRequiredActions();
                        var funcs = role_bll.GetAuthFunctionsByRole(user.UserRoleID);
                        if (funcs.Any())
                            retList.AddRange(funcs);
                        role_bll.CloseConnection();
                    }
                }
            }
            catch (Exception)
            {
                // TODO: Log e asseganzione dei ruoli di default
            }

            return retList;
        }

        private List<AuthFunctionEntity> GetDefaultRequiredActions()
        {
            var requiredRoles = new List<AuthFunctionEntity>()
            {
                new AuthFunctionEntity(
                    "GetUserInfo",
                    "AccountController.cs"
                ),
                new AuthFunctionEntity(
                    "SiteInfoGet",
                    "SiteController.cs"
                ),
                new AuthFunctionEntity(
                    "LocationInfoGet",
                    "LocationController.cs"
                ),
                new AuthFunctionEntity(
                    "StatusDeviceGet",
                    "StatusController.cs"
                ),
                new AuthFunctionEntity(
                    "StatusDisplayGet",
                    "StatusController.cs"
                ),
                new AuthFunctionEntity(
                    "StatusAttribGet",
                    "StatusController.cs"
                ),
                new AuthFunctionEntity(
                    "StatusAlertGet",
                    "StatusController.cs"
                ),
                new AuthFunctionEntity(
                    "StatusAlarmGet",
                    "StatusController.cs"
                )
            };

            return requiredRoles;
        }
    }
}