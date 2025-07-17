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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}
