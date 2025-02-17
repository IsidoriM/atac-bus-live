using CallingClasses;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsHoliday")]
    public class AcsHolidayController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsHolidayGet/{AcsHolidayID}/{AcsHolidayName}/{AcsHolidayYear}/{AcsHolidayMonth}/{AcsHolidayDay}/{SiteID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsHolidayGet(int AcsHolidayID, string AcsHolidayName, int? AcsHolidayYear, int AcsHolidayMonth, int AcsHolidayDay, int SiteID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsHoliday> result;
                AcsHoliday_BLL AcsHoliday_bll = new AcsHoliday_BLL();
                result = AcsHoliday_bll.AcsHolidayGet(AcsHolidayID, DF.Str(AcsHolidayName), AcsHolidayYear, AcsHolidayMonth, AcsHolidayDay, SiteID, PageNumber, PageSize);
                AcsHoliday_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsHoliday.AcsHolidayGet: " + e.Message, "AcsHolidayGet", "AcsHoliday", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsHoliday.AcsHolidayGet: " + e.Message, "AcsHolidayGet", "AcsHoliday", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsHolidayUpd")]
        public HttpResponseMessage AcsHolidayUpd(acsHoliday Item)
        {
            try
            {
                int result;
                AcsHoliday_BLL AcsHoliday_bll = new AcsHoliday_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                   Item.item.AcsHolidayID > 0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                   LoggerOperator.Entity.ACS_HOLIDAY,
                   Item.UserID, Item.RoleID, Item.TenantID,
                   AcsHoliday_bll);
                if (Item.item.AcsHolidayID > 0) lo.SetOldValue(Item.item.AcsHolidayID);
                #endregion
                result = AcsHoliday_bll.AcsHolidayUpd(Item.item);
                #region RDD LoggerOperator
                lo.SetNewValue(result);
                lo.StoreLog();
                #endregion
                AcsHoliday_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsHoliday.AcsHolidayUpd: " + e.Message, "AcsHolidayUpd", "AcsHoliday", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsHoliday.AcsHolidayUpd: " + e.Message, "AcsHolidayUpd", "AcsHoliday", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsHolidayDel/{AcsHolidayID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage AcsHolidayDel(int AcsHolidayID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                int result;
                AcsHoliday_BLL AcsHoliday_bll = new AcsHoliday_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_HOLIDAY,
                    UserID, RoleID, TenantID,
                    AcsHoliday_bll); lo.SetOldValue(AcsHolidayID);
                #endregion
                result = AcsHoliday_bll.AcsHolidayDel(AcsHolidayID);
                #region RDD LoggerOperator
                lo.StoreLog();
                #endregion
                AcsHoliday_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsHoliday.AcsHolidayDel: " + e.Message, "AcsHolidayDel", "AcsHoliday", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsHoliday.AcsHolidayDel: " + e.Message, "AcsHolidayDel", "AcsHoliday", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsHolidayNationalGet")]
        public HttpResponseMessage AcsHolidayNationalGet()
        {
            try
            {
                List<AcsHoliday> result = new List<AcsHoliday>();
                Config_BLL config_bll = new Config_BLL();
                Config config = config_bll.ConfigGet(0, 0, 0, "API_CALENDAR")[0];
                config_bll.CloseConnection();

                String serviceAccountEmail = config.ConfigValue1;
                String privatKey = config.ConfigValue2;

                ServiceAccountCredential credential = new ServiceAccountCredential(
                   new ServiceAccountCredential.Initializer(serviceAccountEmail)
                   {
                       Scopes = new[] { CalendarService.Scope.CalendarReadonly }
                   }.FromPrivateKey(privatKey)
                );

                string ApplicationName = "Google Calendar API .NET Quickstart";
                // Create Google Calendar API service.
                var service = new CalendarService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = ApplicationName,
                });

                // Define parameters of request.
                EventsResource.ListRequest request = service.Events.List(config.ConfigValue3);
                //EventsResource.ListRequest request = service.Events.List("primary");
                request.TimeMin = DateTime.ParseExact("01/01/" + DateTime.Now.Year, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                request.ShowDeleted = false;
                request.SingleEvents = true;
                //request.MaxResults = 10;
                request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

                StringBuilder sb = new StringBuilder();
                String res = "";

                // List events.
                Events events = request.Execute();
                if (events.Items != null && events.Items.Count > 0)
                {
                    int incr = 0;
                    foreach (var eventItem in events.Items)
                    {
                        string when = eventItem.Start.DateTime.ToString();
                        if (String.IsNullOrEmpty(when))
                        {
                            when = eventItem.Start.Date;
                        }
                        sb.AppendLine(eventItem.Summary + " " + when);
                        var d = when.Split(new string[] { "-" }, StringSplitOptions.RemoveEmptyEntries);
                        AcsHoliday a = new AcsHoliday()
                        {
                            AcsHolidayID = incr++,
                            AcsHolidayName = eventItem.Summary,
                            AcsHolidayYear = Int32.Parse(d[0]),
                            AcsHolidayMonth = Int32.Parse(d[1]),
                            AcsHolidayDay = Int32.Parse(d[2])
                        };
                        result.Add(a);
                    }
                }
                else
                {
                }

                res = sb.ToString();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsHoliday.AcsHolidayGet: " + e.Message, "AcsHolidayNationalGet", "AcsHoliday", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsHoliday.AcsHolidayGet: " + e.Message + " | " + e.InnerException.Message, "AcsHolidayNationalGet", "AcsHoliday", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
