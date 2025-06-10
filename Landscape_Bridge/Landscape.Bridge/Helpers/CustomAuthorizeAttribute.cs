using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace Landscape.Bridge.Helpers
{
    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var user = httpContext.User as ClaimsPrincipal;

            if (!user.Identity.IsAuthenticated)
                return false;

            var userIdClaim = user.Claims.FirstOrDefault(c => c.Type == "OneUserID");
            if (userIdClaim == null)
                return false;

            int userId = int.Parse(userIdClaim.Value);

            // Recupera il controller e l'action
            var routeData = httpContext.Request.RequestContext.RouteData;
            string controller = routeData.Values["controller"].ToString();
            string action = routeData.Values["action"].ToString();

            // Recupera i ruoli richiesti per controller/azione
            List<string> requiredRoles = GetRequiredRoles(controller, action);
            if (!requiredRoles.Any())
                return true;

            List<string> userRoles = GetUserRolesFromDb(userId);

            return userRoles.Intersect(requiredRoles, StringComparer.OrdinalIgnoreCase).Any();
        }

        private List<string> GetUserRolesFromDb(int userId)
        {
            var roles = new List<string>();

            return roles;
        }

        private List<string> GetRequiredRoles(string controller, string action)
        {
            var requiredRoles = new List<string>();

            return requiredRoles;
        }
    }
}