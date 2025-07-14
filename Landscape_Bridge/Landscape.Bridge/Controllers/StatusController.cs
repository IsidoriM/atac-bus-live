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
        [CustomAuthorize]
        [HttpGet, Route("GetLastUpdate")]
        public HttpResponseMessage GetLastUpdate()
        {
            return this.CallGet(core.getUrl($"Status/GetLastUpdate"));
        }

        //RDD datetime server UTC
        [CustomAuthorize]
        [HttpGet, Route("GetServerTime")]
        public HttpResponseMessage GetServerTime()
        {
            return this.CallGet(core.getUrl($"Status/GetServerTime"));
        }

        [CustomAuthorize]
        [HttpGet, Route("GetLastUpdate/{SiteID}")]
        public HttpResponseMessage GetLastUpdate(int SiteID)
        {
            return this.CallGet(core.getUrl($"Status/GetLastUpdate/{SiteID}"));
        }

        [CustomAuthorize]
        [HttpPost, Route("StatusDeviceGet")]
        public HttpResponseMessage StatusDeviceGet(StatusDeviceParam Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            return this.CallPost(core.getUrl($"Status/StatusDeviceGet"), core.Content<StatusDeviceParam>(Params));
        }

        [CustomAuthorize]
        [HttpPost, Route("StatusAlarmGet")]
        public HttpResponseMessage StatusAlarmGet(StatusAlarmParam Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            return this.CallPost(core.getUrl($"Status/StatusAlarmGet"), core.Content<StatusAlarmParam>(Params));
        }

        [CustomAuthorize]
        [HttpPost, Route("StatusAttribGet")]
        public HttpResponseMessage StatusAttribGet(StatusAttribParam Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);

            if(Global.AllTenantsEnabled(this))
                Params.UserID = -1;

            return this.CallPost(core.getUrl($"Status/StatusAttribGet"), core.Content<StatusAttribParam>(Params));
        }

        [CustomAuthorize]
        [HttpPost, Route("StatusHistoryGet")]
        public HttpResponseMessage StatusHistoryGet(StatusHistoryParam Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            return this.CallPost(core.getUrl($"Status/StatusHistoryGet"), core.Content<StatusHistoryParam>(Params));
        }

        [CustomAuthorize]
        [HttpPost, Route("StatusClassHistoryGet")]
        public HttpResponseMessage StatusClassHistoryGet(StatusClassHistoryParam Params)
        {
            return this.CallPost(core.getUrl($"Status/StatusClassHistoryGet"), core.Content<StatusClassHistoryParam>(Params));
        }

        [CustomAuthorize]
        [HttpPost, Route("StatusClassHistoryGetNotify")]
        public HttpResponseMessage StatusClassHistoryGetNotify(StatusClassHistoryParam Params)
        {
            return this.CallPost(core.getUrl($"Status/StatusClassHistoryGet"), core.Content<StatusClassHistoryParam>(Params));
        }

        [CustomAuthorize]
        [HttpGet, Route("StatusManintenanceGet/{DeviceID}/{LocationID}")]
        public HttpResponseMessage StatusManintenanceGet(int DeviceID, int LocationID)
        {
            int UserID = Global.GetCurrentUserID(this);

            if(Global.AllTenantsEnabled(this))
                UserID = -1;

           return this.CallGet(core.getUrl($"Status/StatusManintenanceGet/{DeviceID}/{LocationID}/{UserID}/{Global.GetCurrentRoleID(this)}"));
        }

        [CustomAuthorize]
        [HttpGet, Route("StatusAlarmNotifyLevelGet")]
        public HttpResponseMessage StatusAlarmNotifyLevelGet()
        {
          return this.CallGet(core.getUrl($"Status/StatusAlarmNotifyLevelGet"));
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpPost, Route("StatusUpd")]
        public HttpResponseMessage StatusUpd(StatusUpdParams Params)
        {
            Params.UserID = Global.GetCurrentUserID(this);
            Params.RoleID = Global.GetCurrentRoleID(this);

            return this.CallPost(core.getUrl($"Status/StatusUpd"), core.Content<StatusUpdParams>(Params));
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("StatusAlarmStateUpd/{SiteID}/{StatusID}/{AlarmStateID}")]
        public HttpResponseMessage StatusAlarmStateUpd(int SiteID, int StatusID, int AlarmStateID)
        {
            return this.CallGet(core.getUrl($"Status/StatusAlarmStateUpd/{SiteID}/{StatusID}/{AlarmStateID}/{Global.GetCurrentUserID(this)}"));
        }

        [CustomAuthorize]
        [HttpGet, Route("StatusNotifiedUpd/{StatusID}")]
        public HttpResponseMessage StatusNotifiedUpd(String StatusID)
        {
            return this.CallGet(core.getUrl($"Status/StatusNotifiedUpd/{StatusID}"));
        }

        [CustomAuthorize]
        [HttpGet, Route("StatusClassHistoryNotifyFeedbackUpd/{StatusHistoryID}/{FeedbackDate}")]
        public HttpResponseMessage StatusClassHistoryNotifyFeedbackUpd(int StatusHistoryID, string FeedbackDate)
        {
            return this.CallGet(core.getUrl($"Status/StatusClassHistoryNotifyFeedbackUpd/{StatusHistoryID}/{FeedbackDate}"));
        }

        [Authorize(Roles = "Admin, AcsOperator,  Operator")]
        [HttpGet, Route("StatusHistoryUserFeedbackUpd/{StatusID}")]
        public HttpResponseMessage StatusHistoryUserFeedbackUpd(int StatusID)
        {
           return this.CallGet(core.getUrl($"Status/StatusHistoryUserFeedbackUpd/{StatusID}"));
        }
    }
}