using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.LogController;

namespace Landscape.TicketManagement.Controllers
{
    [RoutePrefix("ProcedureStepLog")]
    public class ProcedureStepLogController : ApiController
    {
        [HttpGet, Route("ProcedureStepLogNewGet/{TicketID}/{ProcedureLogID}/{UserID}")]
        public HttpResponseMessage ProcedureStepLogNewGet(int TicketID, int ProcedureLogID, int UserID)
        {
            try
            {
                List<ProcedureStepLog> result;
                ProcedureStepLog_BLL ProcedureStepLog_bll = new ProcedureStepLog_BLL();
                result = ProcedureStepLog_bll.ProcedureStepLogNewGet(UserID, TicketID, ProcedureLogID);
                ProcedureStepLog_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ProcedureStepLog.ProcedureStepLogNewGet: " + e.Message, "ProcedureStepLogNewGet", "ProcedureStepLog", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ProcedureStepLog.ProcedureStepLogNewGet: " + e.Message, "ProcedureStepLogNewGet", "ProcedureStepLog", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("ProcedureStepLogUpd")]
        public HttpResponseMessage ProcedureStepLogUpd(procedureStepLog Item)
        {
            try
            {
                Int32 result;
                ProcedureStepLog_BLL ProcedureStepLog_bll = new ProcedureStepLog_BLL();
                int UserID = Item.UserID;
                result = ProcedureStepLog_bll.ProcedureStepLogUpd(UserID, Item.item);
                ProcedureStepLog_bll.CloseConnection();

                new System.Threading.Thread(() =>
                {//NON GESTITO AL MOMENTO
                    //Notifier.NotifyProcedure(UserID, Item.item.ProcedureStepLogID);
                }).Start();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ProcedureStepLog.ProcedureStepLogUpd: " + e.Message, "ProcedureStepLogUpd", "ProcedureStepLog", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ProcedureStepLog.ProcedureStepLogUpd: " + e.Message, "ProcedureStepLogUpd", "ProcedureStepLog", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

    }
}