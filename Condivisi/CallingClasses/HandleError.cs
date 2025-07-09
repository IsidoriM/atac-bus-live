using Landscape.DB.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Text;
using System.Threading.Tasks;

public static class HandleError
{
    static String ErrMsg(int Code, String Message)
    {
        return Code + "$" + Message;
    }

    public static HttpResponseMessage Handle(this Exception exception, HttpRequestMessage request, AdtAction action, bool debugMode)
    {
        AdtClient.Add(action, AdtType.ERROR, 0, AdtEntityType.CHIAVE, request, exception);

        if (debugMode)
            return request.CreateErrorResponse(HttpStatusCode.InternalServerError, ErrMsg(exception.HResult, exception.Message));
        else
            return request.CreateErrorResponse(HttpStatusCode.InternalServerError, ErrMsg(-1, ""));
    }
}
