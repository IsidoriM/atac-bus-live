using System;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Notifier")]
    public class NotifierController : ApiController
    {
        [Authorize(Roles = "System")]
        [HttpGet, Route("FormatAlarmText/{MultiattribID}/{MultiAttribStateID}/{DeviceID}/{ConfigID}/{ConfigValue}")]
        public HttpResponseMessage FormatAlarmTextAsync(int MultiattribID, int MultiAttribStateID, int DeviceID, int ConfigID, int ConfigValue)
        {
            string command = core.getUrl($"Notifier/FormatAlarmText/{MultiattribID.ToString()}/{MultiAttribStateID.ToString()}/{DeviceID.ToString()}/{ConfigID.ToString()}/{ConfigValue.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("SendEmail")]
        public HttpResponseMessage SendEmailAsync(Email email)
        {
            StringContent parameter = core.Content<Email>(email);
            string command = core.getUrl("Notifier/SendEmail");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("UpdateConfig")]
        public HttpResponseMessage UpdateConfigAsync()
        {
            string command = core.getUrl($"Notifier/UpdateConfig");
            return bridge.CallGet(command);
        }
    }
}