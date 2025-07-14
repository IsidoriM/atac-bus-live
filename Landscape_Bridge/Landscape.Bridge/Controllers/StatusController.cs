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
            try
            {
                return this.CallGet(core.getUrl($"Status/GetLastUpdate"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        //RDD datetime server UTC
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("GetServerTime")]
        public HttpResponseMessage GetServerTime()
        {
            try
            {
                return this.CallGet(core.getUrl($"Status/GetServerTime"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("GetLastUpdate/{SiteID}")]
        public HttpResponseMessage GetLastUpdate(int SiteID)
        {
            try
            {
                return this.CallGet(core.getUrl($"Status/GetLastUpdate/{SiteID}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusDeviceGet")]
        public HttpResponseMessage StatusDeviceGet(StatusDeviceParam Params)
        {
            try
            {
                Params.UserID = Global.GetCurrentUserID(this);
                return this.CallPost(core.getUrl($"Status/StatusDeviceGet"), core.Content<StatusDeviceParam>(Params));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusAlarmGet")]
        public HttpResponseMessage StatusAlarmGet(StatusAlarmParam Params)
        {
            try
            {
                Params.UserID = Global.GetCurrentUserID(this);
                return this.CallPost(core.getUrl($"Status/StatusAlarmGet"), core.Content<StatusAlarmParam>(Params));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusAttribGet")]
        public HttpResponseMessage StatusAttribGet(StatusAttribParam Params)
        {
            try
            {
                Params.UserID = Global.GetCurrentUserID(this);

                if (Global.AllTenantsEnabled(this))
                    Params.UserID = -1;

                return this.CallPost(core.getUrl($"Status/StatusAttribGet"), core.Content<StatusAttribParam>(Params));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusHistoryGet")]
        public HttpResponseMessage StatusHistoryGet(StatusHistoryParam Params)
        {
            try
            {
                Params.UserID = Global.GetCurrentUserID(this);
                return this.CallPost(core.getUrl($"Status/StatusHistoryGet"), core.Content<StatusHistoryParam>(Params));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("StatusClassHistoryGet")]
        public HttpResponseMessage StatusClassHistoryGet(StatusClassHistoryParam Params)
        {
            try
            {
                return this.CallPost(core.getUrl($"Status/StatusClassHistoryGet"), core.Content<StatusClassHistoryParam>(Params));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("StatusClassHistoryGetNotify")]
        public HttpResponseMessage StatusClassHistoryGetNotify(StatusClassHistoryParam Params)
        {
            try
            {
                return this.CallPost(core.getUrl($"Status/StatusClassHistoryGet"), core.Content<StatusClassHistoryParam>(Params));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("StatusManintenanceGet/{DeviceID}/{LocationID}")]
        public HttpResponseMessage StatusManintenanceGet(int DeviceID, int LocationID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);

                if (Global.AllTenantsEnabled(this))
                    UserID = -1;

                return this.CallGet(core.getUrl($"Status/StatusManintenanceGet/{DeviceID}/{LocationID}/{UserID}/{Global.GetCurrentRoleID(this)}"));

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusAlarmNotifyLevelGet")]
        public HttpResponseMessage StatusAlarmNotifyLevelGet()
        {
            try
            {
                return this.CallGet(core.getUrl($"Status/StatusAlarmNotifyLevelGet"));

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpPost, Route("StatusUpd")]
        public HttpResponseMessage StatusUpd(StatusUpdParams Params)
        {
            try
            {
                Params.UserID = Global.GetCurrentUserID(this);
                Params.RoleID = Global.GetCurrentRoleID(this);

                return this.CallPost(core.getUrl($"Status/StatusUpd"), core.Content<StatusUpdParams>(Params));

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("StatusAlarmStateUpd/{SiteID}/{StatusID}/{AlarmStateID}")]
        public HttpResponseMessage StatusAlarmStateUpd(int SiteID, int StatusID, int AlarmStateID)
        {
            try
            {
                return this.CallGet(core.getUrl($"Status/StatusAlarmStateUpd/{SiteID}/{StatusID}/{AlarmStateID}/{Global.GetCurrentUserID(this)}"));


            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusNotifiedUpd/{StatusID}")]
        public HttpResponseMessage StatusNotifiedUpd(String StatusID)
        {
            try
            {
                return this.CallGet(core.getUrl($"Status/StatusNotifiedUpd/{StatusID}"));

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusClassHistoryNotifyFeedbackUpd/{StatusHistoryID}/{FeedbackDate}")]
        public HttpResponseMessage StatusClassHistoryNotifyFeedbackUpd(int StatusHistoryID, string FeedbackDate)
        {
            try
            {
                return this.CallGet(core.getUrl($"Status/StatusClassHistoryNotifyFeedbackUpd/{StatusHistoryID}/{FeedbackDate}"));


            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator,  Operator")]
        [HttpGet, Route("StatusHistoryUserFeedbackUpd/{StatusID}")]
        public HttpResponseMessage StatusHistoryUserFeedbackUpd(int StatusID)
        {
            try
            {
                return this.CallGet(core.getUrl($"Status/StatusHistoryUserFeedbackUpd/{StatusID}"));


            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}