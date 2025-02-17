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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TicketPriority.TicketPriorityGet: " + e.Message, "TicketPriorityGet", "TicketPriority", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TicketPriority.TicketPriorityGet: " + e.Message, "TicketPriorityGet", "TicketPriority", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

    }
}