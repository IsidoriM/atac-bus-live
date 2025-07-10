using Landscape.DB.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Text;
using System.Threading.Tasks;
using Landscape.Server.Controllers;
using System.Security.Claims;
using System.Security.Principal;
using System.Web.Http;

namespace CallBridge
{
	public static class BridgeErrorHandler
	{
        static String ErrMsg(int Code, String Message)
        {
            return Code + "$" + Message;
        }

        public static HttpResponseMessage Handle(this Exception exception, HttpRequestMessage request, ApiController api, AdtAction action, bool debugMode)
        {
            return exception.Handle(request, (ClaimsIdentity)api.User.Identity, action, debugMode);
        }

        public static HttpResponseMessage Handle(this Exception exception, HttpRequestMessage request, ClaimsIdentity claims, AdtAction action, bool debugMode)
        {
            AuditTrailController.Add(claims, AdtAction.GENERIC_BRIDGE_CALL, AdtType.ERROR, 0, AdtEntityType.INTERNAL, request, exception);

            if (debugMode)
                return request.CreateErrorResponse(HttpStatusCode.InternalServerError, ErrMsg(exception.HResult, exception.Message));
            else
                return request.CreateErrorResponse(HttpStatusCode.InternalServerError, ErrMsg(-1, ""));
        }
	}
}