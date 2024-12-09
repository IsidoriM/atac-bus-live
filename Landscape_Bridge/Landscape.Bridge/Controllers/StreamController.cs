using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.IO;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Stream")]
    public class StreamController : ApiController
    {
        static object Lock = new object();
        static Dictionary<int, CamSnapshot> Snapshots = new Dictionary<int, CamSnapshot>();

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("StreamDestGet/{CamDeviceID}/{ViewID}/{DispatcherDeviceID}")]
        public HttpResponseMessage StreamDestGetAsync(int CamDeviceID, int ViewID, int DispatcherDeviceID)
        {
            string command = core.getUrl($"Stream/StreamDestGet/{CamDeviceID.ToString()}/{ViewID.ToString()}/{DispatcherDeviceID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("StreamPmlDestGet/{PmlDeviceID}")]
        public HttpResponseMessage StreamPmlDestGetAsync(int PmlDeviceID)
        {
            string command = core.getUrl($"Stream/StreamPmlDestGet/{PmlDeviceID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StreamAlive")]
        public HttpResponseMessage StreamAliveAsync(CamAlive Alive)
        {
            StringContent parameter = core.Content<CamAlive>(Alive);
            string command = core.getUrl("Stream/StreamAlive");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, System")]
        [HttpPost, Route("SetSnapshot")]
        public HttpResponseMessage SetSnapshotAsync(CamSnapshot Snap)
        {
            StringContent parameter = core.Content<CamSnapshot>(Snap);
            string command = core.getUrl("Stream/SetSnapshot");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("GetSnapshot/{CommandID}")]
        public HttpResponseMessage GetSnapshotAsync(int CommandID)
        {
            string command = core.getUrl($"Stream/GetSnapshot/{CommandID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}