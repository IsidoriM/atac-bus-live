//using CallBridge;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Reflection;

public static class AdtClient
{
    public static string bridgeHost="";
    public const int bridgePort = 5759;

    static AdtClient()
    {
        bridgeHost = GetHost();
    }

    static string GetHost()
    {
        // se sto girando dentro Docker restituisce host.docker.internal che
        // identifica l'ip della macchina fisica che ospita il container

        string debugHost = "127.0.0.1";
        string dockerHost = "host.docker.internal";

        try
        {
            if (System.Net.Dns.GetHostEntry(dockerHost).AddressList.Length > 0)
                return dockerHost;
            else
                return debugHost;
        }
        catch
        {
            return debugHost;
        }
    }


    static void GetUrlInfos(HttpRequestMessage request, out string controller, out string action)
    {
        controller = null;
        action = null;

        var path = request.RequestUri.AbsolutePath.Trim('/'); // rimuove gli slash iniziali/finali
        var segments = path.Split('/');

        if (segments.Length >= 2)
        {
            controller = segments[0];
            action = segments[1];
        }
    }
    
    public static int GetID(object obj)
    {
        var tipo = obj.GetType();

        var keyProperty = tipo
                        .GetProperties()
                        .FirstOrDefault(p => p.GetCustomAttributes(typeof(KeyAttribute), true).Any());

        if (keyProperty != null)
        {
            var value = keyProperty.GetValue(obj);

            // Gestione sia di int che di int?
            if (value != null && (value.GetType() == typeof(int) || value.GetType() == typeof(int?)))
                return Convert.ToInt32(value);
        }
        else
        {
            throw new Exception($"Impossibile scrivere AuditTrail. La classe {obj.GetType().Name} non ha alcuna prorietà [Key] definita.");
        }

        return 0;
    }

    public static string NewGroupID()
    {
        return Guid.NewGuid().ToString();    
    }

    public static void PrepareDML(  HttpRequestMessage request,
                                    ref dynamic auditTrailDml,
                                    dynamic item,
                                    AdtAction AuditTrailActionTypeID,
                                    AdtType AuditTrailTypeID,
                                    AdtEntityType AuditTrailEntityTypeID,
                                    int TenantID,
                                    int userID,
                                    string userName,
                                    string userGivenName,
                                    string userSurname,
                                    string ipAddress,
                                    string sessionID,
                                    string AuditTrailGroupID = "")
    {
        string AuditTrailController, AuditTrailFunction, message = "";

        // estraggo controller e API dalla url
        GetUrlInfos(request, out AuditTrailController, out AuditTrailFunction);

        // popolo la DML AdtClient
        auditTrailDml.AuditTrailUserID = userID;
        auditTrailDml.AuditTrailSessionID = sessionID;
        auditTrailDml.AuditTrailIPAddress = ipAddress;
        auditTrailDml.AuditTrailUserName = userName;
        auditTrailDml.AuditTrailUserGivenName = userGivenName;
        auditTrailDml.AuditTrailUserSurname = userSurname;
        auditTrailDml.AuditTrailActionTypeID = (int)AuditTrailActionTypeID;
        auditTrailDml.AuditTrailEntityID = (int)AuditTrailEntityTypeID;
        auditTrailDml.AuditTrailController = AuditTrailController;
        auditTrailDml.AuditTrailFunction = AuditTrailFunction;
        auditTrailDml.AuditTrailTenantID = TenantID;
        auditTrailDml.AuditTrailItemID = 0;
        auditTrailDml.AuditTrailTypeID = AuditTrailTypeID;
        auditTrailDml.AuditTrailGroupID = AuditTrailGroupID;


        if (item is null)
        {
            message = "Acquisizione DML per Audit Trail con riferimento nullo!";
            auditTrailDml.AuditTrailTypeID = AdtType.ERROR;
        }
        else if (item is Exception) // l'oggetto passato è un'eccezione
        {
            Exception ex = (Exception)item;
            message = $"{ex.Message} {ex?.InnerException?.Message}";
        }
        else if (item is String) // l'oggetto è un messaggio di testo
        {
            message = item;
        }
        else // l'oggetto passato è presumibilmente una DML
        {
            // estraggo l'ID dalla classe 
            auditTrailDml.AuditTrailItemID = GetID(item);

            var cfg = new JsonSerializerSettings
            {
                ContractResolver = new AuditTrailProps(),
                Formatting = Formatting.Indented
            };

            message = JsonConvert.SerializeObject(item, cfg);

            if (message.Length < 3)
                throw new Exception($"Impossibile scrivere AuditTrail. La classe {item.GetType().Name} non ha alcuna prorietà [JsonAlias] definita.");
        }

        auditTrailDml.AuditTrailMessage = message;
    }

    public static HttpResponseMessage Add(  AdtAction AuditTrailActionTypeID,
                                            AdtType AuditTrailTypeID,
                                            int TenantID,
                                            AdtEntityType AuditTrailEntityTypeID,
                                            HttpRequestMessage request,
                                            dynamic item,
                                            string AuditTrailGroupID = "")
    {
        StringContent content;
        String ipAddress = "", sessionID = "", userID = "", userName = "", givenName = "", userSurname = "";

        // estraggo controller e API dalla url
        //GetUrlInfos(request, out AuditTrailController, out AuditTrailFunction);

        // oggetto dinamico perché da qui non vedo le DML
        dynamic auditTrailDml = new ExpandoObject();
            
        // estraggo info varie dall'header
        userID = request.Headers.GetValues("X-UserID").FirstOrDefault();
        ipAddress = request.Headers.GetValues("X-ClientIP").FirstOrDefault();
        sessionID = request.Headers.GetValues("X-SessionID").FirstOrDefault();
        userName = request.Headers.GetValues("X-UserName").FirstOrDefault();
        givenName = request.Headers.GetValues("X-UserGivenName").FirstOrDefault();
        userSurname = request.Headers.GetValues("X-UserSurname").FirstOrDefault();
        
        PrepareDML(request, ref auditTrailDml, item, AuditTrailActionTypeID, AuditTrailTypeID, AuditTrailEntityTypeID,
                   TenantID, userID != "" ? int.Parse(userID) : 0, userName, givenName, userSurname, ipAddress,
                   sessionID, AuditTrailGroupID);

        content = SerializeContent(auditTrailDml);
        
        using (HttpClient client = new HttpClient())
        {
            return client.PostAsync($"http://{bridgeHost}:{bridgePort}/AuditTrail/AuditTrailAdd", content).Result;
        }
    }
          
    static StringContent SerializeContent<T>(T data)
    {
        string json = JsonConvert.SerializeObject(data);
        return new StringContent(json, System.Text.Encoding.UTF8, "application/json");
    }
}

public class AuditTrailProps : DefaultContractResolver
{
    // Restituisce solo le proprietà della DML che hanno definito JsonAlias, rinominandole come indicato
    protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
    {
        return type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetCustomAttribute<JsonAliasAttribute>() != null)
            .Select(p =>
            {
                var aliasAttr = p.GetCustomAttribute<JsonAliasAttribute>();
                var jsonProperty = base.CreateProperty(p, memberSerialization);
                jsonProperty.PropertyName = aliasAttr.Alias;
                return jsonProperty;
            })
            .OrderBy(prop => prop.PropertyName)
            .ToList();
    }
}


