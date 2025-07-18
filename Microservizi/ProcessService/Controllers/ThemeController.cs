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

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("Theme")]
    public class ThemeController : ApiController
    {
        [HttpGet, Route("ThemeGet")]
        public HttpResponseMessage ThemeGet()
        {
            try
            {
                List<Theme> result;
                Theme_BLL auth_bll = new Theme_BLL();
                result = auth_bll.ThemeGet();
                auth_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}