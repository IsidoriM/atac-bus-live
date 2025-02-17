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

namespace Landscape.Streaming.Controllers
{
    [RoutePrefix("Patrol")]
    public class PatrolController : ApiController
    {
        [HttpGet, Route("PatrolGet/{PageNumber}/{PageSize}")]
        public HttpResponseMessage PatrolGet(int PageNumber, int PageSize)
        {
            try
            {
                List<Patrol> result;
                Patrol_BLL Patrol_bll = new Patrol_BLL();
                result = Patrol_bll.PatrolGet(PageNumber, PageSize);
                Patrol_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Patrol.PatrolGet: " + e.Message, "PatrolGet", "Patrol", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Patrol.PatrolGet: " + e.Message, "PatrolGet", "Patrol", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("PatrolUpd")]
        public HttpResponseMessage PatrolUpd(Patrol Item)
        {
            try
            {
                Int32 result;
                Patrol_BLL Patrol_bll = new Patrol_BLL();
                result = Patrol_bll.PatrolUpd(Item);
                Patrol_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Patrol.PatrolUpd: " + e.Message, "PatrolUpd", "Patrol", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Patrol.PatrolUpd: " + e.Message, "PatrolUpd", "Patrol", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("PatrolDel/{PatrolID}")]
        public HttpResponseMessage PatrolDel(int PatrolID)
        {
            try
            {
                Int32 result;
                Patrol_BLL Patrol_bll = new Patrol_BLL();
                result = Patrol_bll.PatrolDel(PatrolID);
                Patrol_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Patrol.PatrolDel: " + e.Message, "PatrolDel", "Patrol", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Patrol.PatrolDel: " + e.Message, "PatrolDel", "Patrol", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}