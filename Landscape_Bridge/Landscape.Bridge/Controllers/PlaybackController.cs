using System;
using System.Web;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.Concurrent;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

using System.IO;
using CallBridge;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Playback")]
    public class PlaybackController : ApiController
    {
        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("PlaybackInfoGet/{StatusHistoryID}")]
        public HttpResponseMessage PlaybackInfoGetAsync(int StatusHistoryID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"Playback/PlaybackInfoGet/{StatusHistoryID.ToString()}/{UserID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}