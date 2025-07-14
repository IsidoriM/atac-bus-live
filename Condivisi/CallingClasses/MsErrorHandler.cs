using Landscape.DB.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Text;
using System.Threading.Tasks;

public static class MsErrorHandler
{
    static String ErrMsg(int Code, String Message)
    {
        return Code + "$" + Message;
    }

    public static HttpResponseMessage Handle(this Exception exception, HttpRequestMessage request, AdtAction action, bool debugMode)
    {
        if(request.RequestUri.ToString().Contains($":{AdtClient.bridgePort}") )
            throw new Exception("MicroserviceErrorhandler va richiamato solo dall'interno dei microservizi. Il Bridge ha il suo gestore di errori.");

        AdtClient.Add(action, AdtType.ERROR, 0, AdtEntityType.INTERNAL, request, exception);

        if (debugMode)
            return request.CreateErrorResponse(HttpStatusCode.InternalServerError, ErrMsg(exception.HResult, exception.Message));
        else
            return request.CreateErrorResponse(HttpStatusCode.InternalServerError, ErrMsg(-1, ""));
    }
}
