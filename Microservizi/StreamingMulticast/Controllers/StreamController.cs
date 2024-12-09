using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

namespace Landscape.StreamingMulticast.Controllers
{
    [RoutePrefix("Stream")]
    public class StreamController : ApiController
    {
        static object Lock = new object();
        static Dictionary<int, CamSnapshot> Snapshots = new Dictionary<int, CamSnapshot>();

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("StreamDestGet/{CamDeviceID}/{ViewID}/{DispatcherDeviceID}")]
        public HttpResponseMessage StreamDestGet(int CamDeviceID, int ViewID, int DispatcherDeviceID)
        {
            try
            {
                List<StreamDest> data;
                Stream_BLL Stream_bll = new Stream_BLL();
                data = Stream_bll.StreamDestGet(CamDeviceID, ViewID, DispatcherDeviceID);
                Stream_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Stream.StreamDestGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Stream.StreamDestGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("StreamPmlDestGet/{PmlDeviceID}")]
        public HttpResponseMessage StreamPmlDestGet(int PmlDeviceID)
        {
            try
            {
                List<StreamPmlDest> data;
                Stream_BLL Stream_bll = new Stream_BLL();
                data = Stream_bll.StreamPmlDestGet(PmlDeviceID);
                Stream_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Stream.StreamPmlDestGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Stream.StreamPmlDestGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StreamAlive")]
        public HttpResponseMessage StreamAlive(CamAlive Alive)
        {
            try
            {
                int UpdatedRows;
                StreamUrl result;
                Stream_BLL Stream_bll = new Stream_BLL();

                result = Stream_bll.StreamAlive(Alive, out UpdatedRows);
                Stream_bll.CloseConnection();

                if (Alive.Playback)
                    Alive.Playback = true;

                if (UpdatedRows > 0)
                    EventsHub.NotifyStreamChange();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StreamAlive: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, System")]
        [HttpPost, Route("SetSnapshot")]
        public HttpResponseMessage SetSnapshot(CamSnapshot Snap)
        {
            try
            {
                Snapshots.Add(Snap.CommandID, Snap);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusUpd: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("GetSnapshot/{CommandID}")]
        public HttpResponseMessage GetSnapshot(int CommandID)
        {
            try
            {
                CamSnapshot result = null;
                result = Snapshots[CommandID];
                Snapshots.Remove(CommandID);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}