using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("LookupService")]
    public class LookupServiceController : ApiController
    {
        [HttpGet, Route("LookupServiceGet")]
        public HttpResponseMessage LookupServiceGet()   
        {
            try
            {
                LookupServiceDTO result;
                LookupService_BLL lookupService_BLL = new LookupService_BLL();
                result = lookupService_BLL.LookupServiceGet();
                lookupService_BLL.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);

            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL LookupService.LookupServiceGet: " + ex.Message, "LookupServiceGet", "LookupService", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));

            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR LookupService.LookupServiceGet: " + ex.Message, "LookupServiceGet", "LookupService", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));

            }

        }

        [HttpGet, Route("LookupAuditTrailGet")]
        public HttpResponseMessage LookupAuditTrailGet()
        {
            try
            {
                LookupAuditTrailDTO result;
                LookupService_BLL lookupService_BLL = new LookupService_BLL();
                result = lookupService_BLL.LookupAuditTrailGet();
                lookupService_BLL.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL LookupService.LookupAuditTrailGet: " + ex.Message, "LookupAuditTrailGet", "LookupService", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR LookupService.LookupAuditTrailGet: " + ex.Message, "LookupAuditTrailGet", "LookupService", "Landscape.ProcessService", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

    }
}
