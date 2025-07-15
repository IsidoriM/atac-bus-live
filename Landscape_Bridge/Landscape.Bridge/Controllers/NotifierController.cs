using System;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;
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
        [CustomAuthorize]
        [HttpGet, Route("FormatAlarmText/{MultiattribID}/{MultiAttribStateID}/{DeviceID}/{ConfigID}/{ConfigValue}")]
        public HttpResponseMessage FormatAlarmTextAsync(int MultiattribID, int MultiAttribStateID, int DeviceID, int ConfigID, int ConfigValue)
        {
            string command = core.getUrl($"Notifier/FormatAlarmText/{MultiattribID.ToString()}/{MultiAttribStateID.ToString()}/{DeviceID.ToString()}/{ConfigID.ToString()}/{ConfigValue.ToString()}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpPost, Route("SendEmail")]
        public HttpResponseMessage SendEmailAsync(Email email)
        {
            StringContent parameter = core.Content<Email>(email);
            string command = core.getUrl("Notifier/SendEmail");
            return this.CallPost(command, parameter);
        }

        [CustomAuthorize]
        [HttpGet, Route("UpdateConfig")]
        public HttpResponseMessage UpdateConfigAsync()
        {
            string command = core.getUrl($"Notifier/UpdateConfig");
            return this.CallGet(command);
        }
    }
}