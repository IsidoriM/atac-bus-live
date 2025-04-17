using CallingClasses;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Web.Configuration;

namespace Landscape.LogController
{
    public static class Log
    {

        public static void WriteError(String text, string Logger, string Thread, string Microservizio, Exception ex)
        {
            LogParCom logCom = new LogParCom()
            {
                User = "NoUser",
                IpAdress = "NoIpAdr",
                Thread = Thread,
                Microservizio = Microservizio
            };
            LogPar log = new LogPar()
            {
                Logger = Logger,
                Message = text
            };
            logDati parameter = new logDati()
            {
                App = log,
                logCom = logCom,
                Tipo = 4,
                Err = ex
            };
            StringContent param = core.Content<logDati>(parameter);
            string command = core.getUrl();
            bridge.PostLog(command, param);
        }

        public static void WriteInfo(String text, string Logger, string Thread, string Microservizio)
        {
            LogParCom logCom = new LogParCom()
            {
                User = "NoUser",
                IpAdress = "NoIpAdr",
                Thread = Thread,
                Microservizio = Microservizio
            };
            LogPar log = new LogPar()
            {
                Logger = Logger,
                Message = text
            };
            logDati parameter = new logDati()
            {
                App = log,
                logCom = logCom,
                Tipo = 4,
                Err = null
            };
            StringContent param = core.Content<logDati>(parameter);
            string command = core.getUrl();
            bridge.PostLog(command, param);
        }
    }

    public class core
    {
        public static string getUrl()
        {
            string UriLog = WebConfigurationManager.AppSettings["LogUrl"];
            return $"{UriLog}Log/insertLog";
        }

        public static StringContent Content<Type>(Type data)
        {
            string json = JsonConvert.SerializeObject(data);
            return new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        }
    }
}

public static class bridge
{
    public static HttpResponseMessage PostLog(string command, StringContent cache)
    {
        try
        { 
            using (HttpClient client = new HttpClient())
            {
                HttpRequestMessage requestMessage = new
                HttpRequestMessage(HttpMethod.Post, command);
                requestMessage.Content = cache;
                return client.SendAsync(requestMessage).Result;
            }
        }
        catch
        {
            return null;
        }
    }
}
