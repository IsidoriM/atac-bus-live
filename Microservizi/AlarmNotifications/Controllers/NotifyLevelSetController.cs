using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyLevelSet")]
    public class NotifyLevelSetController : ApiController
    {
        [HttpGet, Route("NotifyLevelSetGet/{NotifyLevelSetID}/{DeviceID}/{SiteID}/{LocationID}/{PageNumber}/{PageSize}/{DeviceName}/{MultiAttribName}/{TenantID}")]
        public HttpResponseMessage NotifyLevelSetGet(int NotifyLevelSetID, int DeviceID, int SiteID, int LocationID, int PageNumber, int PageSize, String DeviceName, String MultiAttribName, int TenantID)
        {
            try
            {
                List<NotifyLevelSet> result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetGet(TenantID, NotifyLevelSetID, DeviceID, SiteID, LocationID, PageNumber, PageSize, DF.Str(DeviceName), DF.Str(MultiAttribName));
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevelSet.NotifyLevelSetGet: " + e.Message, "NotifyLevelSetGet", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevelSet.NotifyLevelSetGet: " + e.Message, "NotifyLevelSetGet", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyEdgeDeviceGet")]
        public HttpResponseMessage NotifyEdgeDeviceGet()
        {
            try
            {
                List<NotifyEdgeDevice> result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyEdgeDeviceGet();
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevelSet.NotifyEdgeDeviceGet: " + e.Message, "NotifyEdgeDeviceGet", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevelSet.NotifyEdgeDeviceGet: " + e.Message, "NotifyEdgeDeviceGet", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyEdgeUsersGet/{NotifyGroupID}")]
        public HttpResponseMessage NotifyEdgeUsersGet(int NotifyGroupID)
        {
            try
            {
                List<NotifyEdgeUser> result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyEdgeUsersGet(NotifyGroupID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevelSet.NotifyEdgeUsersGet: " + e.Message, "NotifyEdgeUsersGet", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevelSet.NotifyEdgeUsersGet: " + e.Message, "NotifyEdgeUsersGet", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("NotifyLevelSetUpd")]
        public HttpResponseMessage NotifyLevelSetUpd(NotifyLevelSet Item)
        {
            try
            {
                Int32 result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetUpd(Item);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevelSet.NotifyLevelSetUpd: " + e.Message, "NotifyLevelSetUpd", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevelSet.NotifyLevelSetUpd: " + e.Message, "NotifyLevelSetUpd", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("NotifyLevelSetChk")]
        public HttpResponseMessage NotifyLevelSetChk(NotifyLevelSet Item)
        {
            try
            {
                Int32 result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetChk(Item);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevelSet.NotifyLevelSetChk: " + e.Message, "NotifyLevelSetChk", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevelSet.NotifyLevelSetChk: " + e.Message, "NotifyLevelSetChk", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyLevelSetDel/{NotifyLevelSetID}")]
        public HttpResponseMessage NotifyLevelSetDel(int NotifyLevelSetID)
        {
            try
            {
                Int32 result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetDel(NotifyLevelSetID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevelSet.NotifyLevelSetDel: " + e.Message, "NotifyLevelSetDel", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevelSet.NotifyLevelSetDel: " + e.Message, "NotifyLevelSetDel", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyLevelSetFill/{DefaultLevelID}")]
        public HttpResponseMessage NotifyLevelSetFill(int DefaultLevelID)
        {
            try
            {
                Int32 result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetFill(DefaultLevelID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevelSet.NotifyLevelSetFill: " + e.Message, "NotifyLevelSetFill", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevelSet.NotifyLevelSetFill: " + e.Message, "NotifyLevelSetFill", "NotifyLevelSet", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}