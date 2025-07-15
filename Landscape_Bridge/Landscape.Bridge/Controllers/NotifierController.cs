using CallBridge;
using CallingClasses;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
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
            try
            {
                string command = core.getUrl($"Notifier/FormatAlarmText/{MultiattribID.ToString()}/{MultiAttribStateID.ToString()}/{DeviceID.ToString()}/{ConfigID.ToString()}/{ConfigValue.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "System")]
        [CustomAuthorize]
        [HttpPost, Route("SendEmail")]
        public HttpResponseMessage SendEmailAsync(Email email)
        {
            

            try
            {
                StringContent parameter = core.Content<Email>(email);
                string command = core.getUrl("Notifier/SendEmail");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

        [Authorize(Roles = "Admin")]
        [CustomAuthorize]
        [HttpGet, Route("UpdateConfig")]
        public HttpResponseMessage UpdateConfigAsync()
        {
           

            try
            {
                string command = core.getUrl($"Notifier/UpdateConfig");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}