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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUserType.AcsUserTypeGet: " + e.Message, "AcsUserTypeGet", "AcsUserType", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUserType.AcsUserTypeGet: " + e.Message, "AcsUserTypeGet", "AcsUserType", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (bll != null)
                    bll.CloseConnection();
            }
        }
    }
}
