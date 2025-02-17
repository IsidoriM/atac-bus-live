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

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsTime")]
    public class AcsTimeController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsTimeGet/{AcsTimeID}/{AcsTimeName}/{AcsTimeHourStart}/{AcsTimeHourEnd}" +
            //"/{AcsTimeWeekDay1}/{AcsTimeWeekDay2}/{AcsTimeWeekDay3}/{AcsTimeWeekDay4}" +
            //"/{AcsTimeWeekDay5}/{AcsTimeWeekDay6}/{AcsTimeWeekDay7}" +
            "/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsTimeGet(int AcsTimeID, string AcsTimeName, string AcsTimeHourStart, string AcsTimeHourEnd,
            //bool? AcsTimeWeekDay1, bool? AcsTimeWeekDay2, bool? AcsTimeWeekDay3, bool? AcsTimeWeekDay4,
            //bool? AcsTimeWeekDay5, bool? AcsTimeWeekDay6, bool? AcsTimeWeekDay7,
            int PageNumber, int PageSize)
        {
            try
            {
                List<AcsTime> result;
                AcsTime_BLL AcsTime_bll = new AcsTime_BLL();
                result = AcsTime_bll.AcsTimeGet(AcsTimeID, DF.Str(AcsTimeName), DF.Str(AcsTimeHourStart), DF.Str(AcsTimeHourEnd),
                    //AcsTimeWeekDay1, AcsTimeWeekDay2, AcsTimeWeekDay3, AcsTimeWeekDay4,
                    //AcsTimeWeekDay5, AcsTimeWeekDay6, AcsTimeWeekDay7,
                    PageNumber, PageSize);
                AcsTime_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsTime.AcsTimeGet: " + e.Message, "AcsTimeGet", "AcsTime", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsTime.AcsTimeGet: " + e.Message, "AcsTimeGet", "AcsTime", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsTimeUpd")]
        public HttpResponseMessage AcsTimeUpd(acsTime Item)
        {
            try
            {
                int result;
                AcsTime_BLL AcsTime_bll = new AcsTime_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                   Item.item.AcsTimeID > 0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                   LoggerOperator.Entity.ACS_TIME,
                   Item.UserID, Item.RoleID, Item.TenantID,
                   AcsTime_bll);
                if (Item.item.AcsTimeID > 0) lo.SetOldValue(Item.item.AcsTimeID);
                #endregion
                result = AcsTime_bll.AcsTimeUpd(Item.item);
                #region RDD LoggerOperator
                lo.SetNewValue(result);
                lo.StoreLog();
                #endregion
                AcsTime_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsTime.AcsTimeUpd: " + e.Message, "AcsTimeUpd", "AcsTime", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsTime.AcsTimeUpd: " + e.Message, "AcsTimeUpd", "AcsTime", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsTimeDel/{AcsTimeID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage AcsTimeDel(int AcsTimeID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                int result;
                AcsTime_BLL AcsTime_bll = new AcsTime_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_TIME,
                    UserID, RoleID, TenantID,
                    AcsTime_bll); lo.SetOldValue(AcsTimeID);
                #endregion
                result = AcsTime_bll.AcsTimeDel(AcsTimeID);
                #region RDD LoggerOperator
                lo.StoreLog();
                #endregion
                AcsTime_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsTime.AcsTimeDel: " + e.Message, "AcsTimeDel", "AcsTime", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsTime.AcsTimeDel: " + e.Message, "AcsTimeDel", "AcsTime", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
