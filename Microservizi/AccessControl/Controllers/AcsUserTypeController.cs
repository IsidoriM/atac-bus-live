using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsUserType")]
    public class AcsUserTypeController : ApiController
    {
        [HttpGet, Route("AcsUserTypeGet")]
        public HttpResponseMessage AcsUserTypeGet()
        {
            var bll = new AcsUserType_BLL();
            try
            {
                List<AcsUserType> result = bll.AcsUserTypeGet();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (bll != null)
                    bll.CloseConnection();
            }
        }
    }
}
