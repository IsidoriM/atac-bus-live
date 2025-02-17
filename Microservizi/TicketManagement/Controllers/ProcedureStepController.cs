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
    [RoutePrefix("ProcedureStep")]
    public class ProcedureStepController : ApiController
    {
        [HttpGet, Route("ProcedureStepGet/{ProcedureStepID}/{ProcedureStepProcedureID}/{PageNumber}/{PageSize}/{ProcedureStepDescr}")]
        public HttpResponseMessage ProcedureStepGet(int ProcedureStepID, int ProcedureStepProcedureID, int PageNumber, int PageSize, String ProcedureStepDescr)
        {
            try
            {
                List<ProcedureStep> result;
                ProcedureStep_BLL ProcedureStep_bll = new ProcedureStep_BLL();

                result = ProcedureStep_bll.ProcedureStepGet(ProcedureStepID,
                                                            ProcedureStepProcedureID,
                                                            PageNumber,
                                                            PageSize,
                                                            DF.Str(ProcedureStepDescr));
                ProcedureStep_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ProcedureStep.ProcedureStepGet: " + e.Message, "ProcedureStepGet", "ProcedureStep", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ProcedureStep.ProcedureStepGet: " + e.Message, "ProcedureStepGet", "ProcedureStep", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("ProcedureStepUpd")]
        public HttpResponseMessage ProcedureStepUpd(ProcedureStep Item)
        {
            try
            {
                Int32 result;
                ProcedureStep_BLL ProcedureStep_bll = new ProcedureStep_BLL();
                result = ProcedureStep_bll.ProcedureStepUpd(Item);
                ProcedureStep_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ProcedureStep.ProcedureStepUpd: " + e.Message, "ProcedureStepUpd", "ProcedureStep", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ProcedureStep.ProcedureStepUpd: " + e.Message, "ProcedureStepUpd", "ProcedureStep", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("ProcedureStepDel/{ProcedureStepID}")]
        public HttpResponseMessage ProcedureStepDel(int ProcedureStepID)
        {
            try
            {
                Int32 result;
                ProcedureStep_BLL ProcedureStep_bll = new ProcedureStep_BLL();
                result = ProcedureStep_bll.ProcedureStepDel(ProcedureStepID);
                ProcedureStep_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ProcedureStep.ProcedureStepDel: " + e.Message, "ProcedureStepDel", "ProcedureStep", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ProcedureStep.ProcedureStepDel: " + e.Message, "ProcedureStepDel", "ProcedureStep", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("ProcedureStepSwp/{ProcedureStepID1}/{ProcedureStepID2}/{ProcedureStepOrder1}/{ProcedureStepOrder2}")]
        public HttpResponseMessage ProcedureStepSwp(int ProcedureStepID1, int ProcedureStepID2,
                                                    int ProcedureStepOrder1, int ProcedureStepOrder2)
        {
            try
            {
                Int32 result;
                ProcedureStep_BLL ProcedureStep_bll = new ProcedureStep_BLL();
                result = ProcedureStep_bll.ProcedureStepSwp(ProcedureStepID1, ProcedureStepID2,
                                                            ProcedureStepOrder1, ProcedureStepOrder2);
                ProcedureStep_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ProcedureStep.ProcedureStepSwp: " + e.Message, "ProcedureStepSwp", "ProcedureStep", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ProcedureStep.ProcedureStepSwp: " + e.Message, "ProcedureStepSwp", "ProcedureStep", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}