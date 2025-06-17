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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Gender.GenderGet: " + e.Message, "GenderGet", "Gender", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Gender.GenderGet: " + e.Message, "GenderGet", "Gender", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (gender_bll != null)
                    gender_bll.CloseConnection();
            }
        }
    }
}
