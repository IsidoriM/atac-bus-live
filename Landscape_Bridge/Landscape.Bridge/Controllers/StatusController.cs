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

namespace Landscape.WebSite.Controllers
{
    [RoutePrefix("Status")]
    public class StatusController : ApiController
    {
        static object Lock = new object();
        static DateTime? _LastUpdate = DateTime.Now;
        static ConcurrentDictionary<int, DateTime?> SiteLastUpdate = new ConcurrentDictionary<int, DateTime?>();

        public static DateTime? LastUpdate
        {
            get { lock (Lock) return _LastUpdate; }
            set { lock (Lock) _LastUpdate = value; }
        }

        DateTime? GetSiteLastUpdate(int SiteID)
        {
            DateTime? ret;
            SiteLastUpdate.TryGetValue(SiteID, out ret);
            return ret;
        }

        public static void SetSiteLastUpdate(int SiteID)
        {
            DateTime now = DateTime.Now;
            SiteLastUpdate.AddOrUpdate(SiteID, now, (key, old) => now);
            LastUpdate = now;
        }

        void AddSiteLastUpdateIfEmpty(int SiteID)
        {
            if (SiteID > 0)
                SiteLastUpdate.TryAdd(SiteID, DateTime.Now);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("GetLastUpdate")]
        public HttpResponseMessage GetLastUpdate()
        {
            return Request.CreateResponse(HttpStatusCode.OK, LastUpdate);
        }

        //RDD datetime server UTC
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("GetServerTime")]
        public HttpResponseMessage GetServerTime()
        {
            return Request.CreateResponse(HttpStatusCode.OK, DateTime.UtcNow);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("GetLastUpdate/{SiteID}")]
        public HttpResponseMessage GetLastUpdate(int SiteID)
        {
            AddSiteLastUpdateIfEmpty(SiteID);
            return Request.CreateResponse(HttpStatusCode.OK, GetSiteLastUpdate(SiteID));
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusDeviceGet")]
        public HttpResponseMessage StatusDeviceGet(StatusDeviceParam Params)
        {
            try
            {
                List<StatusDevice> result;
                Status_BLL status_bll = new Status_BLL();
                int UserID = Global.GetCurrentUserID(this);
                // int TenantID = Global.GetCurrentRoleID(this) == (int)Const.UserRoles.Admin ? -1 : Global.GetCurrentTenantID(this);
                int TenantID = Global.GetCurrentTenantID(this);
                result = status_bll.StatusDeviceGet(UserID, TenantID, Params);
                status_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusDeviceGet: " + e.Message, "StatusDeviceGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusDeviceGet: " + e.Message, "StatusDeviceGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusAlarmGet")]
        public HttpResponseMessage StatusAlarmGet(StatusAlarmParam Params)
        {
            try
            {
                List<StatusAlarm> result;
                Status_BLL status_bll = new Status_BLL();
                AddSiteLastUpdateIfEmpty(Params.SiteID);
                result = status_bll.StatusAlarmGet(Global.GetCurrentUserID(this), Global.GetCurrentTenantID(this), Params);
                status_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusAlarmGet: " + e.Message, "StatusAlarmGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusAlarmGet: " + e.Message, "StatusAlarmGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusAttribGet")]
        public HttpResponseMessage StatusAttribGet(StatusAttribParam Params)
        {
            try
            {
                List<StatusAttrib> result;
                Status_BLL status_bll = new Status_BLL();
                int UserID = Global.GetCurrentUserID(this);
                // int TenantID = Global.GetCurrentRoleID(this) == (int)Const.UserRoles.Admin ? -1 : Global.GetCurrentTenantID(this);
                int TenantID = Global.GetCurrentTenantID(this);
                result = status_bll.StatusAttribGet(UserID, TenantID, Params);
                status_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusAttribGet: " + e.Message, "StatusAttribGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusAttribGet: " + e.Message, "StatusAttribGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("StatusHistoryGet")]
        public HttpResponseMessage StatusHistoryGet(StatusHistoryParam Params)
        {
            try
            {
                List<StatusHistory> result;
                Status_BLL status_bll = new Status_BLL();
                result = status_bll.StatusHistoryGet(Global.GetCurrentUserID(this), Params);
                status_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusHistoryGet: " + e.Message, "StatusHistoryGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusHistoryGet: " + e.Message, "StatusHistoryGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("StatusClassHistoryGet")]
        public HttpResponseMessage StatusClassHistoryGet(StatusClassHistoryParam Params)
        {
            try
            {
                List<StatusClassHistory> result;
                Status_BLL status_bll = new Status_BLL();
                result = status_bll.StatusClassHistoryGet(Params);
                status_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusClassHistoryGet: " + e.Message, "StatusHistoryGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusClassHistoryGet: " + e.Message, "StatusHistoryGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("StatusClassHistoryGetNotify")]
        public HttpResponseMessage StatusClassHistoryGetNotify(StatusClassHistoryParam Params)
        {
            try
            {
                List<StatusClassHistory> result;
                Status_BLL status_bll = new Status_BLL();
                result = status_bll.StatusClassHistoryGetNotify(Params);
                status_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusClassHistoryGet: " + e.Message, "StatusClassHistoryGetNotify", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusClassHistoryGet: " + e.Message, "StatusClassHistoryGetNotify", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("StatusManintenanceGet/{DeviceID}/{LocationID}")]
        public HttpResponseMessage StatusManintenanceGet(int DeviceID, int LocationID)
        {
            try
            {
                List<StatusMaintenance> result;
                Status_BLL status_bll = new Status_BLL();
                int UserID = Global.GetCurrentUserID(this);
                int TenantID = Global.GetCurrentRoleID(this) == (int)Const.UserRoles.Admin ? -1 : Global.GetCurrentTenantID(this);

                result = status_bll.StatusManintenanceGet(UserID, TenantID, DeviceID, LocationID);
                status_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusManintenanceGet: " + e.Message, "StatusManintenanceGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusManintenanceGet: " + e.Message, "StatusManintenanceGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusAlarmNotifyLevelGet")]
        public HttpResponseMessage StatusAlarmNotifyLevelGet()
        {
            try
            {
                List<StatusAlarmNotifyLevel> result;
                Status_BLL status_bll = new Status_BLL();
                result = status_bll.StatusAlarmNotifyLevelGet();
                status_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusAlarmNotifyLevelGet: " + e.Message, "StatusAlarmNotifyLevelGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusAlarmNotifyLevelGet: " + e.Message, "StatusAlarmNotifyLevelGet", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpPost, Route("StatusUpd")]
        public HttpResponseMessage StatusUpd(StatusUpdParams Params)
        {
            try
            {
                Int32 result;
                Command cmd;
                CamRecState camState;
                List<CamRec> camDevices;
                string[] commands = null;
                string[] cmdParams;
                int[] Site = new int[] { };
                int[] PmlDevice = new int[] { };
                Status_BLL status_bll = new Status_BLL();
                int UserID = Global.GetCurrentUserID(this);
                int StatusHistoryID = 0;
                CamRec_BLL camrec_bll;
                List<Device> devices = new List<Device>();
                string paramsFormat = "{{\"StatusHistoryID\":{0},\"PreTime\":{1},\"PostTime\":{2}}}";

                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                    LoggerOperator.Crud.UPDATE,
                    LoggerOperator.Entity.DEVICE,
                    Global.GetCurrentUserID(this), Global.GetCurrentRoleID(this), Global.GetCurrentTenantID(this),
                    status_bll);
                lo.SetOldValue(Params.DeviceID, Params.AttribID);
                #endregion

                result = status_bll.StatusUpd(UserID, Params, ref Site, ref PmlDevice, ref StatusHistoryID, ref commands);
                var resulthistoryclass = status_bll.StatusClassUpd(StatusHistoryID);
                // eseguo eventuali comandi relativi ad una regola associata allo stato modificato
                foreach (string cmdStr in commands)
                {
                    cmdParams = cmdStr.Split('-');

                    cmd = new Command();
                    cmd.CommandTypeID = int.Parse(cmdParams[0]);
                    cmd.CommandDeviceID = int.Parse(cmdParams[1]);
                    cmd.CommandParams = cmdParams[2];
                    cmd.CommandUserID = UserID;
                    CommandController.CommandRun(cmd, UserID);
                }

                #region RDD LoggerOperator
                lo.SetNewValue(Params.DeviceID, Params.AttribID);
                lo.StoreLog();
                #endregion


                foreach (int PmlID in PmlDevice)
                {
                    if (PmlID > 0)
                        CommandController.SetPmlLastUpdate(PmlID);
                }

                if (Params.MultiAttribStateID > 0) // i cambiamenti di stato vengono segnalati in tempo reale alla pagina web via SignalR
                {
                    StatusAttrib attr = status_bll.StatusDisplayGet(Params);
                    EventsHub.NotifyAttribChange(attr);
                }

                foreach (int SiteID in Site)
                {
                    if (SiteID > 0)
                        SetSiteLastUpdate(SiteID);
                }

                status_bll.CloseConnection();

                // inserimento eventuali comandi di registrazione associati all'allarme
                if (Global.CamRecEnable && Params.MultiAttribStateID > 0 && StatusHistoryID > 0)
                {
                    camState = Global.CamsRecStates.FirstOrDefault(_ => _.CamRecStateMultiAttribStateID == Params.MultiAttribStateID);
                    camDevices = Global.CamsRec.Where(_ => _.CamRecDeviceID == Params.DeviceID).ToList();

                    if (camState != null && camDevices.Count > 0)
                    {
                        foreach (CamRec cam in camDevices)
                        {
                            cmd = new Command();
                            cmd.Direct = true;
                            cmd.CommandDeviceID = cam.CamRecCamDeviceID;
                            cmd.CommandTypeID = Global.CamRecCommandTypeID;
                            cmd.CommandUserID = UserID;
                            cmd.CommandParams = String.Format(paramsFormat, StatusHistoryID, camState.CamRecStatePreTimeSec, camState.CamRecStatePostTimeSec);
                            CommandController.CommandRun(cmd, UserID);
                        }

                        camrec_bll = new CamRec_BLL();
                        camrec_bll.CamRecRequestAdd(StatusHistoryID);
                    }
                }

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusUpd: " + e.Message, "StatusUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusUpd: " + e.Message, "StatusUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("StatusAlarmStateUpd/{SiteID}/{StatusID}/{AlarmStateID}")]
        public HttpResponseMessage StatusAlarmStateUpd(int SiteID, int StatusID, int AlarmStateID)
        {
            try
            {
                Int32 result;
                Status_BLL status_bll = new Status_BLL();
                int UserID = Global.GetCurrentUserID(this);

                // update the status
                result = status_bll.StatusAlarmStateUpd(UserID, StatusID, AlarmStateID);
                status_bll.CloseConnection();

                // save the last update date for the device site
                SetSiteLastUpdate(SiteID);

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusAlarmStateUpd: " + e.Message, "StatusAlarmStateUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusAlarmStateUpd: " + e.Message, "StatusAlarmStateUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusNotifiedUpd/{StatusID}")]
        public HttpResponseMessage StatusNotifiedUpd(String StatusID)
        {
            try
            {
                Int32 result;
                Status_BLL status_bll = new Status_BLL();

                result = status_bll.StatusNotifiedUpd(StatusID);
                status_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusNotifyedUpd: " + e.Message, "StatusNotifiedUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusNotifyedUpd: " + e.Message, "StatusNotifiedUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


        [Authorize(Roles = "System")]
        [HttpGet, Route("StatusClassHistoryNotifyFeedbackUpd/{StatusHistoryID}/{FeedbackDate}")]
        public HttpResponseMessage StatusClassHistoryNotifyFeedbackUpd(int StatusHistoryID, string FeedbackDate)
        {
            try
            {

                Int32 result;
                Status_BLL status_bll = new Status_BLL();
                var date = new DateTime(long.Parse(FeedbackDate));
                result = status_bll.StatusClassHistoryNotifyUpd(StatusHistoryID, date);
                status_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusClassHistoryNotifyUpd: " + e.Message, "StatusClassHistoryNotifyFeedbackUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusClassHistoryNotifyUpd: " + e.Message, "StatusClassHistoryNotifyFeedbackUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
        [Authorize(Roles = "Admin, AcsOperator,  Operator")]
        [HttpGet, Route("StatusHistoryUserFeedbackUpd/{StatusID}")]
        public HttpResponseMessage StatusHistoryUserFeedbackUpd(int StatusID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                Int32 result;
                Status_BLL status_bll = new Status_BLL();
                var date = DateTime.UtcNow;
                result = status_bll.StatusHistoryUserFeedbackUpd(StatusID, UserID, RoleID, date);
                #region FG LoggerOperator
                if (result != -1)
                {
                    LoggerOperator lo = new LoggerOperator(
                       LoggerOperator.Crud.FEEDBACK,
                       LoggerOperator.Entity.STATUS_HISTORY,
                       Global.GetCurrentUserID(this), Global.GetCurrentRoleID(this), Global.GetCurrentTenantID(this),
                       status_bll);
                    lo.SetNewValue(result, -1);
                    lo.StoreLog();
                }

                #endregion
                status_bll.CloseConnection();
                LastUpdate = DateTime.Now;
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Status.StatusClassHistoryNotifyUpd: " + e.Message, "StatusHistoryUserFeedbackUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Status.StatusClassHistoryNotifyUpd: " + e.Message, "StatusHistoryUserFeedbackUpd", "Status", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}