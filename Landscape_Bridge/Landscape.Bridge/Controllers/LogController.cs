using CallingClasses;
using Landscape.DB.DML;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;

//using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WriteLog.Core;
using WriteLog.Models;
using FromBodyAttribute = System.Web.Http.FromBodyAttribute;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using RouteAttribute = System.Web.Http.RouteAttribute;


namespace Landscape.Bridge.Controllers
{
    [RoutePrefix("Log")]
    public class LogController : ApiController
    {
        [HttpPost, Route("insertLog")]
        public HttpResponseMessage insertLog([FromBody] logDati _request)
        {
            Logging.WriteLog(_request.App, _request.logCom, _request.Tipo, _request.Err);
            return Request.CreateResponse(HttpStatusCode.OK);
        }


        [HttpGet, Route("getLog/{id}")]
        public HttpResponseMessage GetLog(long id)
        {
            LogLandscape data = Logging.GetSingle(id);
            return data != null ? Request.CreateResponse(HttpStatusCode.OK, data) : Request.CreateResponse(HttpStatusCode.NotFound);
        }

        [HttpGet]
        [Route("getAllLog")]
        public HttpResponseMessage getAllLog()
        {
            List<LogLandscape> data = Logging.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
