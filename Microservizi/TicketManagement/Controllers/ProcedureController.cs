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
    [RoutePrefix("Procedure")]
    public class ProcedureController : ApiController
    {
        [HttpGet, Route("ProcedureGet/{ProcedureID}/{ProcedureDeviceID}/{ProcedureDeviceTypeID}/" +
                        "{ProcedureDeviceModelID}/{ProcedureMultiAttribStateID}/" +
                        "{PageNumber}/{PageSize}/{ProcedureName}/{ProcedureDescr}/{UserID}")]

        public HttpResponseMessage ProcedureGet(int ProcedureID,
                                                int ProcedureDeviceID,
                                                int ProcedureDeviceTypeID,
                                                int ProcedureDeviceModelID,
                                                int ProcedureMultiAttribStateID,
                                                int PageNumber,
                                                int PageSize,
                                                String ProcedureName,
                                                String ProcedureDescr,
                                                int UserID)
        {
            try
            {
                List<Procedure> result;
                Procedure_BLL Procedure_bll = new Procedure_BLL();

                result = Procedure_bll.ProcedureGet(ProcedureID,
                                                    DF.Str(ProcedureName),
                                                    DF.Str(ProcedureDescr),
                                                    ProcedureDeviceID,
                                                    ProcedureDeviceTypeID,
                                                    ProcedureDeviceModelID,
                                                    ProcedureMultiAttribStateID,
                                                    PageNumber,
                                                    PageSize);
                Procedure_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Procedure.ProcedureGet: " + e.Message, "ProcedureGet", "Procedure", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Procedure.ProcedureGet: " + e.Message, "ProcedureGet", "Procedure", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("ProcedureAlarmGet/{DeviceID}/{MultiAttribStateID}")]
        public HttpResponseMessage ProcedureAlarmGet(int DeviceID, int MultiAttribStateID)
        {
            try
            {
                List<Procedure> result;
                Procedure_BLL Procedure_bll = new Procedure_BLL();
                result = Procedure_bll.ProcedureAlarmGet(DeviceID, MultiAttribStateID);
                Procedure_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Procedure.ProcedureAlarmGet: " + e.Message, "ProcedureAlarmGet", "Procedure", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Procedure.ProcedureAlarmGet: " + e.Message, "ProcedureAlarmGet", "Procedure", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("ProcedureUpd")]
        public HttpResponseMessage ProcedureUpd(Procedure Item)
        {
            try
            {
                Int32 result;
                Procedure_BLL Procedure_bll = new Procedure_BLL();
                result = Procedure_bll.ProcedureUpd(Item);
                Procedure_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Procedure.ProcedureUpd: " + e.Message, "ProcedureUpd", "Procedure", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Procedure.ProcedureUpd: " + e.Message, "ProcedureUpd", "Procedure", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("ProcedureDel/{ProcedureID}")]
        public HttpResponseMessage ProcedureDel(int ProcedureID)
        {
            try
            {
                Int32 result;
                Procedure_BLL Procedure_bll = new Procedure_BLL();

                result = Procedure_bll.ProcedureDel(ProcedureID);
                Procedure_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Procedure.ProcedureDel: " + e.Message, "ProcedureDel", "Procedure", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Procedure.ProcedureDel: " + e.Message, "ProcedureDel", "Procedure", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}