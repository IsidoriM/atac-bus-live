using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("LogOperator")]
    public class LogOperatorController : ApiController
    {

        [HttpPost, Route("LogOperatorGet")]
        public HttpResponseMessage LogOperatorGet(logOperatorGetParam Params)
        {
            try
            {
                List <LogOperator> result = null;
                LogOperator_BLL LogOperator_bll = new LogOperator_BLL();
                Params.item.DateTo = Params.item.DateTo.Date + new TimeSpan(23, 59, 59);
                result = LogOperator_bll.LogOperatorTenantGet(Params.UserID, Params.TenantID, Params.item);
                LogOperator_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL LogOperator.LogOperatorGet: " + e.Message, "LogOperatorGet", "LogOperator", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR LogOperator.LogOperatorGet: " + e.Message, "LogOperatorGet", "LogOperator", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("LogOperatorUpd")]
        public HttpResponseMessage LogOperatorUpd(LogOperator Item)
        {
            try
            {
                int result;
                LogOperator_BLL LogOperator_bll = new LogOperator_BLL();
                result = LogOperator_bll.LogOperatorUpd(Item);
                LogOperator_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL LogOperator.LogOperatorUpd: " + e.Message, "LogOperatorUpd", "LogOperator", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR LogOperator.LogOperatorUpd: " + e.Message, "LogOperatorUpd", "LogOperator", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}
