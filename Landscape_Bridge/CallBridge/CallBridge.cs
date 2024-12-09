using corespace;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;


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

        //public static async Task<HttpResponseMessage> CallGet(string command)
        //{
        //    HttpResponseMessage Res;
        //    using (var client = new HttpClient())
        //    {
        //        client.BaseAddress = new Uri(command);
        //        //Res = await client.GetAsync(command).ConfigureAwait(false);
        //        Res = await client.GetAsync(command);
        //    }
        //    return Res;
        //}

        //public static async Task<HttpResponseMessage> CallPost(string command, StringContent cache)
        //{
        //    HttpResponseMessage Res;
        //    using (var client = new HttpClient())
        //    {
        //        client.BaseAddress = new Uri(command);
        //        //Res = await client.PostAsync(command, cache).ConfigureAwait(false);
        //        Res = await client.PostAsync(command, cache);
        //    }
        //    return Res;
        //}
    }
}

namespace corespace
{
    public class core
    {
        public static string getUrl(string apiUrl)
        {
            return $"http://localhost:5000/LandscapeGateway/{apiUrl}";
        }

        public static StringContent Content<Type>(Type data)
        {
            string json = JsonConvert.SerializeObject(data);
            return new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        }
    }

}
