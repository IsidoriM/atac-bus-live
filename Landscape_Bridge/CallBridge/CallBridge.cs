using CallBridge;
using corespace;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace CallBridge
{
    public static class bridge
    {
        public static HttpResponseMessage CallGet(string command)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpRequestMessage requestMessage = new
                HttpRequestMessage(HttpMethod.Get, command);
                return client.SendAsync(requestMessage).Result;
            }
        }
        public static HttpResponseMessage CallPost(string command, StringContent cache)
        {
            using (HttpClient client = new HttpClient())
            {
                HttpRequestMessage requestMessage = new
                HttpRequestMessage(HttpMethod.Post, command);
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
            //int index = apiUrl.IndexOf("/");
            //string route = string.Empty;
            //if (index > 0)
            //    route = apiUrl.Substring(0, index);
            //else
            //    route = apiUrl;
            ////IConfigurationRoot configuration = new ConfigurationBuilder().AddJsonFile("EndPoint.json").Build();
            ////string Porta = configuration.GetSection(route)["port"];
            //string Porta = Gateway.ports(route);
            //string Url = $"http://localhost:{Porta}/{apiUrl}";
            //return Url;
        }
        public static StringContent Content<Type>(Type data)
        {
            string json = JsonConvert.SerializeObject(data);
            return new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        }
    }

}
