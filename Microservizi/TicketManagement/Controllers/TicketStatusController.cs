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
    [RoutePrefix("TicketStatus")]
    public class TicketStatusController : ApiController
    {
        [HttpGet, Route("TicketStatusGet")]
        public HttpResponseMessage TicketStatusGet()
        {
            try
            {
                List<TicketStatus> result;
                TicketStatus_BLL TicketStatus_bll = new TicketStatus_BLL();
                result = TicketStatus_bll.TicketStatusGet();
                TicketStatus_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TicketStatus.TicketStatusGet: " + e.Message, "TicketStatusGet", "TicketStatus", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TicketStatus.TicketStatusGet: " + e.Message, "TicketStatusGet", "TicketStatus", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

    }
}