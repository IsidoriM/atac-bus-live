using CallBridge;
using corespace;
using Landscape.Bridge.Helpers;
using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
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
using System.Web;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AlarmCommands")]
    public class AlarmCommadsController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("AlarmCommandsGet/{SiteID}/{DeviceID}/{AttribID}/{MultiAttribStateID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AlarmCommandsGetAsync(int SiteID, int DeviceID, int AttribID, int MultiAttribStateID, int PageNumber, int PageSize)
        {
            try
            {
                int TenantID = -1;
                string command = core.getUrl($"AlarmCommands/AlarmCommandsGet/{SiteID.ToString()}/{DeviceID.ToString()}/{AttribID.ToString()}/{MultiAttribStateID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{TenantID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AlarmCommandsUpd")]
        public HttpResponseMessage AlarmCommandsUpdAsync(AlarmsCommand Item)
        {
            

            try
            {
                StringContent parameter = core.Content<AlarmsCommand>(Item);
                string command = core.getUrl("AlarmCommands/AlarmCommandsUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [CustomAuthorize]
        [HttpGet, Route("AlarmCommandsDel/{AlarmCommandsID}")]
        public HttpResponseMessage AlarmCommandsDelAsync(int AlarmCommandsID)
        {
           

            try
            {
                string command = core.getUrl($"AlarmCommands/AlarmCommandsDel/{AlarmCommandsID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

    }
}