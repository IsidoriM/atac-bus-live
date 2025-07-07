//using CallBridge;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;

public static class AuditTrailClient
{
    public static HttpResponseMessage Add(HttpRequestMessage request, dynamic auditTrailDml)
    {
        StringContent content;
        String ipAddress = "", sessionID = "", userID = "";
            
        userID = request.Headers.GetValues("X-UserID").FirstOrDefault();
        ipAddress = request.Headers.GetValues("X-ClientIP").FirstOrDefault();
        sessionID = request.Headers.GetValues("X-SessionID").FirstOrDefault();

        // popolo l'oggetto con i valori che ho ricevuto nell'header
        auditTrailDml.AuditTrailUserID = userID != "" ? int.Parse(userID) : 0;
        auditTrailDml.SessionID = sessionID;
        auditTrailDml.AuditTrailIPAddress = ipAddress;

        content = SerializeContent(auditTrailDml);
        
        using (HttpClient client = new HttpClient())
        {
            return client.PostAsync($"http://localhost:5759/AuditTrail/AuditTrailAdd", content).Result;
        }
    }
          
    static StringContent SerializeContent<T>(T data)
    {
        string json = JsonConvert.SerializeObject(data);
        return new StringContent(json, System.Text.Encoding.UTF8, "application/json");
    }
}


