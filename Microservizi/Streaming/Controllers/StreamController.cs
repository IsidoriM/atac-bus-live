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
    [RoutePrefix("Stream")]
    public class StreamController : ApiController
    {
        static object Lock = new object();
        static Dictionary<int, CamSnapshot> Snapshots = new Dictionary<int, CamSnapshot>();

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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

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
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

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
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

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
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}