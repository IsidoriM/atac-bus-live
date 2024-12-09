using System;
using System.Linq;
using System.Web.Http;
using System.Collections.Generic;
using Microsoft.Owin.Security.OAuth;

namespace Landscape.CurrentDeviceStatus
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));

            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultDeviceStatusApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
