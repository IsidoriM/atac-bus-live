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
    [RoutePrefix("AcsCommand")]
    public class AcsCommandController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpGet, Route("AcsCommandGet/{Param}")]
        public HttpResponseMessage AcsCommandGet(int Param)
        {
            try
            {
                List<AcsCommand> result;
                AcsCommand_BLL AcsCommand_bll = new AcsCommand_BLL();
                result = AcsCommand_bll.AcsCommandGet();
                AcsCommand_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsCommand.AcsCommandGet: " + e.Message, "AcsCommandGet", "AcsCommand", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCommand.AcsCommandGet: " + e.Message, "AcsCommandGet", "AcsCommand", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpGet, Route("AcsCommandDel/{AcsCommandID}")]
        public HttpResponseMessage AcsCommandDel(int AcsCommandID)
        {
            try
            {
                int result;
                AcsCommand_BLL AcsCommand_bll = new AcsCommand_BLL();
                result = AcsCommand_bll.AcsCommandDel(AcsCommandID);
                AcsCommand_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsCommand.AcsCommandDel: " + e.Message, "AcsCommandDel", "AcsCommand", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCommand.AcsCommandDel: " + e.Message, "AcsCommandDel", "AcsCommand", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
