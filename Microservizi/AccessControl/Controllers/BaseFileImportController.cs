using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    public abstract class BaseFileImportController<T> : ApiController where T : class, new()
    {
        //protected static Dictionary<string, T> requests = new Dictionary<string, T>();
        //protected virtual int MaxRequestMinutes => 30;

        //protected void SaveRequest(string requestId, T item)
        //{
        //    requests[requestId] = item;
        //}

        ////oggetto della richiesta associato a requestId
        //protected virtual T GetItemById(string requestId)
        //{
        //    return requests.ContainsKey(requestId) ? requests[requestId] : null;
        //}

        //protected void RemoveOldRequests(Func<T, DateTime> requestDateSelector)
        //{
        //    var now = DateTime.Now;
        //    requests = requests
        //        .Where(r => requestDateSelector(r.Value) > now.AddMinutes(-MaxRequestMinutes))
        //        .ToDictionary(r => r.Key, r => r.Value);
        //}

        //[HttpGet]
        //[Route("GetResponse/{RequestID}")]
        //public virtual HttpResponseMessage GetResponse(string RequestID)
        //{
        //    if (requests.ContainsKey(RequestID))
        //    {
        //        var result = requests[RequestID];
        //        return Request.CreateResponse(HttpStatusCode.OK, result);
        //    }

        //    return Request.CreateResponse(HttpStatusCode.OK, new { ErrorMessage = "Richiesta non trovata." });
        //}
    }
}
