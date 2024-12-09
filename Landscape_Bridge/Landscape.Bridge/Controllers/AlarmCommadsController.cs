using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Web;
using System.Web.Http;
using CallBridge;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AlarmCommands")]
    public class AlarmCommadsController : ApiController
    {
        [Authorize(Roles = "System, Admin")]
        [HttpGet, Route("AlarmCommandsGet/{SiteID}/{DeviceID}/{AttribID}/{MultiAttribStateID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AlarmCommandsGetAsync(int SiteID, int DeviceID, int AttribID, int MultiAttribStateID, int PageNumber, int PageSize)
        {
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"AlarmCommands/AlarmCommandsGet/{SiteID.ToString()}/{DeviceID.ToString()}/{AttribID.ToString()}/{MultiAttribStateID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AlarmCommandsUpd")]
        public HttpResponseMessage AlarmCommandsUpdAsync(AlarmsCommand Item)
        {
            StringContent parameter = core.Content<AlarmsCommand>(Item);
            string command = core.getUrl("AlarmCommands/AlarmCommandsUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AlarmCommandsDel/{AlarmCommandsID}")]
        public HttpResponseMessage AlarmCommandsDelAsync(int AlarmCommandsID)
        {
            string command = core.getUrl($"AlarmCommands/AlarmCommandsDel/{AlarmCommandsID.ToString()}");
            return bridge.CallGet(command);
        }

    }
}