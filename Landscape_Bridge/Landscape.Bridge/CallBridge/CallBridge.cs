using CallBridge;
using corespace;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Web.Http;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;
using WriteLog.Core;
using WriteLog.Models;

using Landscape.Server;

namespace CallBridge
{
    public static class bridge
    {
        public static HttpResponseMessage CallGet(this ApiController api, string command)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpRequestMessage requestMessage = new
                HttpRequestMessage(HttpMethod.Get, command);

                requestMessage.Headers.Add("X-UserID", Global.GetCurrentUserID(api).ToString());
                requestMessage.Headers.Add("X-ClientIP", Global.GetCurrentClientIP(api));
                requestMessage.Headers.Add("X-SessionID", Global.GetCurrentSessionID(api));
                requestMessage.Headers.Add("X-UserName", Global.GetCurrentUserName(api));
                requestMessage.Headers.Add("X-UserGivenName", Global.GetCurrentUserGivenName(api));
                requestMessage.Headers.Add("X-UserSurname", Global.GetCurrentUserSurname(api));

                return client.SendAsync(requestMessage).Result;
            }
        }

        public static HttpResponseMessage CallPost(this ApiController api, string command, StringContent cache)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpRequestMessage requestMessage = new
                HttpRequestMessage(HttpMethod.Post, command);

                requestMessage.Headers.Add("X-UserID", Global.GetCurrentUserID(api).ToString());
                requestMessage.Headers.Add("X-ClientIP", Global.GetCurrentClientIP(api));
                requestMessage.Headers.Add("X-SessionID", Global.GetCurrentSessionID(api));
                requestMessage.Headers.Add("X-UserName", Global.GetCurrentUserName(api));
                requestMessage.Headers.Add("X-UserGivenName", Global.GetCurrentUserGivenName(api));
                requestMessage.Headers.Add("X-UserSurname", Global.GetCurrentUserSurname(api));

                requestMessage.Content = cache;
                return client.SendAsync(requestMessage).Result;
            }
        }
    }
}

namespace corespace
{
    public class core
    {
        public static string getUrl(string apiUrl)
        {
            return Gateway.ports(apiUrl);
        }
        public static StringContent Content<Type>(Type data)
        {
            string json = JsonConvert.SerializeObject(data);
            return new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        }
    }

}
