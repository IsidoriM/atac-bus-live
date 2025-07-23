using CallBridge;
using CallingClasses;
using DocumentFormat.OpenXml.Office2010.Excel;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Microsoft.AspNetCore.Mvc;
using System;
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
    //    [HttpPost, Route("insertLog")]
    //    public HttpResponseMessage insertLog([FromBody] logDati _request)
    //    {
    //        try
    //        {
    //            Logging.WriteLog(_request.App, _request.logCom, _request.Tipo, _request.Err);
    //            return Request.CreateResponse(HttpStatusCode.OK);
    //        }

    //        catch (Exception e)
    //        {
    //            return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
    //        }
           
    //    }


    //    [HttpGet, Route("getLog/{id}")]
    //    public HttpResponseMessage GetLog(long id)
    //    {
    //        try
    //        {
    //            LogLandscape data = Logging.GetSingle(id);
    //            return data != null ? Request.CreateResponse(HttpStatusCode.OK, data) : Request.CreateResponse(HttpStatusCode.NotFound);

    //        }

    //        catch (Exception e)
    //        {
    //            return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
    //        }

    //   }

    //    [HttpGet]
    //    [Route("getAllLog")]
    //    public HttpResponseMessage getAllLog()
    //    {
    //        try
    //        {
    //            List<LogLandscape> data = Logging.GetAll();
    //            return Request.CreateResponse(HttpStatusCode.OK, data);
    //        }

    //        catch (Exception e)
    //        {
    //            return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
    //        }
            
    //    }
    }
}
