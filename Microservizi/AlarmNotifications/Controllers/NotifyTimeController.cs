using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyTime")]
    public class NotifyTimeController : ApiController
    {
        [HttpGet, Route("NotifyTimeGet/{NotifyTimeID}/{NotifyTimeName}/{NotifyTimeHourStart}/{NotifyTimeHourEnd}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyTimeGet(int NotifyTimeID, string NotifyTimeName, string NotifyTimeHourStart, string NotifyTimeHourEnd,
            int PageNumber, int PageSize)
        {
            try
            {
                List<NotifyTime> result;
                NotifyTime_BLL NotifyTime_bll = new NotifyTime_BLL();
                result = NotifyTime_bll.NotifyTimeGet(NotifyTimeID, DF.Str(NotifyTimeName), DF.Str(NotifyTimeHourStart), DF.Str(NotifyTimeHourEnd),
                    PageNumber, PageSize);
                NotifyTime_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyTime.NotifyTimeGet: " + e.Message, "NotifyTimeGet", "NotifyTime", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyTime.NotifyTimeGet: " + e.Message, "NotifyTimeGet", "NotifyTime", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("NotifyTimeUpd")]
        public HttpResponseMessage NotifyTimeUpd(notifyTime Item)
        {
            try
            {
                int result;
                NotifyTime_BLL NotifyTime_bll = new NotifyTime_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                   Item.item.NotifyTimeID > 0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                   LoggerOperator.Entity.ACS_TIME,
                   Item.UserID, Item.RoleID, Item.TenantID,
                   NotifyTime_bll);
                if (Item.item.NotifyTimeID > 0) lo.SetOldValue(Item.item.NotifyTimeID);
                #endregion
                result = NotifyTime_bll.NotifyTimeUpd(Item.item);
                #region RDD LoggerOperator
                lo.SetNewValue(result);
                lo.StoreLog();
                #endregion
                NotifyTime_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyTime.NotifyTimeUpd: " + e.Message, "NotifyTimeUpd", "NotifyTime", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyTime.NotifyTimeUpd: " + e.Message, "NotifyTimeUpd", "NotifyTime", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyTimeDel/{NotifyTimeID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage NotifyTimeDel(int NotifyTimeID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                int result;
                NotifyTime_BLL NotifyTime_bll = new NotifyTime_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_TIME,
                    UserID, RoleID, TenantID,
                    NotifyTime_bll); lo.SetOldValue(NotifyTimeID);
                #endregion
                result = NotifyTime_bll.NotifyTimeDel(NotifyTimeID);
                #region RDD LoggerOperator
                lo.StoreLog();
                #endregion
                NotifyTime_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyTime.NotifyTimeDel: " + e.Message, "NotifyTimeDel", "NotifyTime", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyTime.NotifyTimeDel: " + e.Message, "NotifyTimeDel", "NotifyTime", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
