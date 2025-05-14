using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Landscape.WebSite.Controllers
{
    [RoutePrefix("Status")]
    public class StatusController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("GetLastUpdate")]
        public HttpResponseMessage GetLastUpdate()
        {
            return bridge.CallGet(core.getUrl($"Status/GetLastUpdate"));
        }

        //RDD datetime server UTC
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("GetServerTime")]
        public HttpResponseMessage GetServerTime()
        {
            return bridge.CallGet(core.getUrl($"Status/GetServerTime"));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("GetLastUpdate/{SiteID}")]
        public HttpResponseMessage GetLastUpdate(int SiteID)
        {
            return bridge.CallGet(core.getUrl($"Status/GetLastUpdate/{SiteID}"));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusDeviceGet")]
        public HttpResponseMessage StatusDeviceGet(StatusDeviceParam Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            Params.TenantID = Global.GetCurrentTenantID(this);
            return bridge.CallPost(core.getUrl($"Status/StatusDeviceGet"), core.Content<StatusDeviceParam>(Params));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusAlarmGet")]
        public HttpResponseMessage StatusAlarmGet(StatusAlarmParam Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            Params.TenantID = Global.GetCurrentTenantID(this);
            return bridge.CallPost(core.getUrl($"Status/StatusAlarmGet"), core.Content<StatusAlarmParam>(Params));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusAttribGet")]
        public HttpResponseMessage StatusAttribGet(StatusAttribParam Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            Params.TenantID = Global.GetCurrentTenantID(this);
            return bridge.CallPost(core.getUrl($"Status/StatusAttribGet"), core.Content<StatusAttribParam>(Params));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusHistoryGet")]
        public HttpResponseMessage StatusHistoryGet(StatusHistoryParam Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            return bridge.CallPost(core.getUrl($"Status/StatusHistoryGet"), core.Content<StatusHistoryParam>(Params));
        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("StatusClassHistoryGet")]
        public HttpResponseMessage StatusClassHistoryGet(StatusClassHistoryParam Params)
        {
            return bridge.CallPost(core.getUrl($"Status/StatusClassHistoryGet"), core.Content<StatusClassHistoryParam>(Params));
        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("StatusClassHistoryGetNotify")]
        public HttpResponseMessage StatusClassHistoryGetNotify(StatusClassHistoryParam Params)
        {
            return bridge.CallPost(core.getUrl($"Status/StatusClassHistoryGet"), core.Content<StatusClassHistoryParam>(Params));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("StatusManintenanceGet/{DeviceID}/{LocationID}")]
        public HttpResponseMessage StatusManintenanceGet(int DeviceID, int LocationID)
        {
           return bridge.CallGet(core.getUrl($"Status/StatusManintenanceGet/{DeviceID}/{LocationID}/{Global.GetCurrentUserID(this)}/{Global.GetCurrentRoleID(this)}/{Global.GetCurrentTenantID(this)}"));
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusAlarmNotifyLevelGet")]
        public HttpResponseMessage StatusAlarmNotifyLevelGet()
        {
          return bridge.CallGet(core.getUrl($"Status/StatusAlarmNotifyLevelGet"));
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpPost, Route("StatusUpd")]
        public HttpResponseMessage StatusUpd(StatusUpdParams Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            Params.RoleID = Global.GetCurrentRoleID(this);
            Params.TenantID = Global.GetCurrentTenantID(this);

            return bridge.CallPost(core.getUrl($"Status/StatusUpd"), core.Content<StatusUpdParams>(Params));
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("StatusAlarmStateUpd/{SiteID}/{StatusID}/{AlarmStateID}")]
        public HttpResponseMessage StatusAlarmStateUpd(int SiteID, int StatusID, int AlarmStateID)
        {
            return bridge.CallGet(core.getUrl($"Status/StatusAlarmStateUpd/{SiteID}/{StatusID}/{AlarmStateID}/{Global.GetCurrentUserID(this)}"));
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusNotifiedUpd/{StatusID}")]
        public HttpResponseMessage StatusNotifiedUpd(String StatusID)
        {
            return bridge.CallGet(core.getUrl($"Status/StatusNotifiedUpd/{StatusID}"));
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusClassHistoryNotifyFeedbackUpd/{StatusHistoryID}/{FeedbackDate}")]
        public HttpResponseMessage StatusClassHistoryNotifyFeedbackUpd(int StatusHistoryID, string FeedbackDate)
        {
            return bridge.CallGet(core.getUrl($"Status/StatusClassHistoryNotifyFeedbackUpd/{StatusHistoryID}/{FeedbackDate}"));
        }

        [Authorize(Roles = "Admin, AcsOperator,  Operator")]
        [HttpGet, Route("StatusHistoryUserFeedbackUpd/{StatusID}")]
        public HttpResponseMessage StatusHistoryUserFeedbackUpd(int StatusID)
        {
           return bridge.CallGet(core.getUrl($"Status/StatusHistoryUserFeedbackUpd/{StatusID}/{Global.GetCurrentUserID(this)}/{Global.GetCurrentRoleID(this)}/{Global.GetCurrentTenantID(this)}"));
        }
    }
}