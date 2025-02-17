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
    [RoutePrefix("ProcedureLog")]
    public class ProcedureLogController : ApiController
    {
        [HttpGet, Route("ProcedureLogNewGet/{TicketID}/{DeviceID}/{MultiAttribStateID}/{StatusUpdate}/{UserID}")]
        public HttpResponseMessage ProcedureLogNewGet(int TicketID, int DeviceID, int MultiAttribStateID, String StatusUpdate, int UserID)
        {
            try
            {
                List<ProcedureLog> result;
                ProcedureLog_BLL ProcedureLog_bll = new ProcedureLog_BLL();
                result = ProcedureLog_bll.ProcedureLogNewGet(UserID, TicketID, DeviceID, MultiAttribStateID, DF.Dt(StatusUpdate));
                ProcedureLog_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ProcedureLog.ProcedureLogNewGet: " + e.Message, "ProcedureLogNewGet", "ProcedureLog", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ProcedureLog.ProcedureLogNewGet: " + e.Message, "ProcedureLogNewGet", "ProcedureLog", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}