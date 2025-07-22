using System;
using System.Web;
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
using Landscape.DB.DML.AuditTrailFilter;
using System.Linq;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("AuditTrail")]
    public class AuditTrailController : ApiController
    {
        [HttpPost, Route("AuditTrailFilterGet")]
        public HttpResponseMessage AuditTrailFilterGet(AuditTrailFilterRequest request)
        {
            AuditTrail_BLL auditTrail_BLL = new AuditTrail_BLL();

            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                int totalPages;
                int totalCount;

                List<AuditTrailFilterResultDTO> result = auditTrail_BLL.AuditTrailFilterGet(
                    request.UserID,
                    request.Param,
                    out totalPages,
                    out totalCount
                );

                var response = new
                {
                    List = result,
                    _TotalPages = totalPages,
                    _TotalCount = totalCount
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
            finally
            {
                if (auditTrail_BLL != null)
                    auditTrail_BLL.CloseConnection();
            }
        }



    }
}