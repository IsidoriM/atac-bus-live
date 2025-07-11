using System;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.Concurrent;

using System.Drawing;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.IO.Packaging;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Streaming")]
    public class StreamingController : ApiController
    {
        const int MaxFrameAgeMs = 3000;
        static ConcurrentDictionary<int, CameraFrame> DeviceFrames = new ConcurrentDictionary<int, CameraFrame>();

        [Authorize(Roles = "System")]
        [HttpPost, Route("SetCameraFrame")]
        public HttpResponseMessage SetCameraFrameAsync(CameraFrame Item)
        {
            try
            {
                StringContent parameter = core.Content<CameraFrame>(Item);
                string command = core.getUrl("Streaming/SetCameraFrame");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("GetCameraFrame/{DeviceID}/{Scale}/{Quality}")]
        public HttpResponseMessage GetCameraFrameAsync(int DeviceID, int Scale, int Quality)
        {
            try
            {
                string command = core.getUrl($"Streaming/GetCameraFrame/{DeviceID.ToString()}/{Scale.ToString()}/{Quality.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}
