using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.Streaming.Controllers
{
    [RoutePrefix("View")]
    public class ViewController : ApiController
    {

        [HttpGet, Route("ViewGet/{ViewID}/{PageNumber}/{PageSize}/{ViewName}/{Patrol}")]
        public HttpResponseMessage ViewGet(int ViewID, int PageNumber, int PageSize, String ViewName, int Patrol)
        {
            try
            {
                List<View> result;
                View_BLL View_bll = new View_BLL();
                result = View_bll.ViewGet(ViewID, DF.Str(ViewName), PageNumber, PageSize, Patrol == 1);
                View_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("ViewUpd")]
        public HttpResponseMessage ViewUpd(View Item)
        {
            try
            {
                Int32 result;
                View_BLL View_bll = new View_BLL();
                result = View_bll.ViewUpd(Item);
                View_bll.CloseConnection();
                EventsHub.NotifyStreamChange();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

        [HttpGet, Route("ViewDel/{ViewID}")]
        public HttpResponseMessage ViewDel(int ViewID)
        {
            try
            {
                Int32 result;
                View_BLL View_bll = new View_BLL();
                result = View_bll.ViewDel(ViewID);
                View_bll.CloseConnection();
                EventsHub.NotifyStreamChange();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}