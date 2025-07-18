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

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("Gender")]
    public class GenderController : ApiController
    {
        [HttpGet, Route("GenderGet")]
        public HttpResponseMessage GenderGet()
        {
            var gender_bll = new Gender_BLL();
            try
            {
                List<Gender> result = gender_bll.GenderGet();
                return Request.CreateResponse(HttpStatusCode.OK, result); 
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (gender_bll != null)
                    gender_bll.CloseConnection();
            }
        }
    }
}
