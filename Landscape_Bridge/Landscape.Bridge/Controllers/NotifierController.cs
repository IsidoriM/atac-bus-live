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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Notifier")]
    public class NotifierController : ApiController
    {
        [Authorize(Roles = "System")]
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