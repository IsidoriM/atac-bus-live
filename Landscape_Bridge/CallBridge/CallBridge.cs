using CallBridge;
using corespace;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;
using WriteLog.Core;
using WriteLog.Models;

namespace CallBridge
{
    public static class bridge
    {
        public static HttpResponseMessage CallGet(dynamic global, string command)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpRequestMessage requestMessage = new
                HttpRequestMessage(HttpMethod.Get, command);
                
                requestMessage.Headers.Add("X-UserID", global.GetCurrentUserID());
                requestMessage.Headers.Add("X-ClientIP", global.GetCurrentClientIP());

                return client.SendAsync(requestMessage).Result;
            }
        }

        public static HttpResponseMessage CallPost(dynamic global, string command, StringContent cache)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpRequestMessage requestMessage = new
                HttpRequestMessage(HttpMethod.Post, command);

                requestMessage.Headers.Add("X-UserID", global.GetCurrentUserID());
                requestMessage.Headers.Add("X-ClientIP", global.GetCurrentClientIP());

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
