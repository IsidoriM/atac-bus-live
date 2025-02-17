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
    [RoutePrefix("PatrolView")]
    public class PatrolViewController : ApiController
    {
        [HttpGet, Route("PatrolViewGet/{PatrolID}")]
        public HttpResponseMessage PatrolViewGet(int PatrolID)
        {
            try
            {
                List<PatrolView> result;
                PatrolView_BLL PatrolView_bll = new PatrolView_BLL();
                result = PatrolView_bll.PatrolViewGet(PatrolID);
                PatrolView_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL PatrolView.PatrolViewGet: " + e.Message, "PatrolViewGet", "PatrolView", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PatrolView.PatrolViewGet: " + e.Message, "PatrolViewGet", "PatrolView", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("PatrolViewUpd")]
        public HttpResponseMessage PatrolViewUpd(PatrolView Item)
        {
            try
            {
                Int32 result;
                PatrolView_BLL PatrolView_bll = new PatrolView_BLL();
                result = PatrolView_bll.PatrolViewUpd(Item);
                PatrolView_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL PatrolView.PatrolViewUpd: " + e.Message, "PatrolViewUpd", "PatrolView", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PatrolView.PatrolViewUpd: " + e.Message, "PatrolViewUpd", "PatrolView", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("PatrolViewDel/{PatrolViewID}")]
        public HttpResponseMessage PatrolViewDel(int PatrolViewID)
        {
            try
            {
                Int32 result;
                PatrolView_BLL PatrolView_bll = new PatrolView_BLL();
                result = PatrolView_bll.PatrolViewDel(PatrolViewID);
                PatrolView_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL PatrolView.PatrolViewDel: " + e.Message, "PatrolViewDel", "PatrolView", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PatrolView.PatrolViewDel: " + e.Message, "PatrolViewDel", "PatrolView", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("PatrolViewSwp/{PatrolViewID1}/{PatrolViewID2}/{PatrolViewOrder1}/{PatrolViewOrder2}")]
        public HttpResponseMessage PatrolViewSwp(int PatrolViewID1, int PatrolViewID2, int PatrolViewOrder1, int PatrolViewOrder2)
        {
            try
            {
                Int32 result;
                PatrolView_BLL PatrolView_bll = new PatrolView_BLL();
                result = PatrolView_bll.PatrolViewSwp(PatrolViewID1, PatrolViewID2, PatrolViewOrder1, PatrolViewOrder2);
                PatrolView_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL PatrolView.PatrolViewSwp: " + e.Message, "PatrolViewSwp", "PatrolView", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PatrolView.PatrolViewSwp: " + e.Message, "PatrolViewSwp", "PatrolView", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}