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

namespace Landscape.TicketManagement.Controllers
{
    [RoutePrefix("TicketPriority")]
    public class TicketPriorityController : ApiController
    {

        [HttpGet, Route("TicketPriorityGet")]
        public HttpResponseMessage TicketPriorityGet()
        {
            try
            {
                List<TicketPriority> result;
                TicketPriority_BLL TicketPriority_bll = new TicketPriority_BLL();
                result = TicketPriority_bll.TicketPriorityGet();
                TicketPriority_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

    }
}