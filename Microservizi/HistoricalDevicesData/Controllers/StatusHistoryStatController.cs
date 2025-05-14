using System;
using System.Net;
using System.Data;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Drawing;

using System.Windows.Forms.DataVisualization.Charting;
using System.Linq;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.LogController;
using Landscape.Server;

namespace Landscape.HistoricalDevicesData.Controllers
{
    [RoutePrefix("StatusHistoryStat")]
    public class StatStateController : ApiController
    {
        [HttpPost, Route("StatusHistoryStatGet")]
        public HttpResponseMessage StatusHistoryStatGet(statusHistoryStatParam Params)
        {
            try
            {
                int count;
                int UserID, TenantID;
                int totalCount;
                int totalPages;
                int pageNumber = Params.item.PageNumber;
                int pageSize = Params.item.PageSize;
                Params.item.PageNumber = 0;
                Params.item.PageSize = 0;

                StatusHistoryStat total = new StatusHistoryStat();
                List<StatusHistoryStat> list = new List<StatusHistoryStat>();
                List<StatusHistoryStat> listPage = new List<StatusHistoryStat>();
                StatusHistoryStatResult result = new StatusHistoryStatResult();

                Params.item.DateFrom = Params.item.DateFrom.Date;
                Params.item.DateTo = Params.item.DateTo.Date + new TimeSpan(23, 59, 59);

                if (!DF.CheckNumbersStr(Params.item.LocationID) ||
                    !DF.CheckNumbersStr(Params.item.SiteID) ||
                    !DF.CheckNumbersStr(Params.item.MultiAttribStateID) ||
                    !DF.CheckNumbersStr(Params.item.DeviceID) ||
                    !DF.CheckNumbersStr(Params.item.DeviceModelID) ||
                    !DF.CheckNumbersStr(Params.item.DeviceTypeID) ||
                    !DF.CheckNumbersStr(Params.item.AttribID))
                    return Request.CreateResponse(HttpStatusCode.OK, -1);

                UserID = Params.UserID;
                TenantID = Params.TenantID;

                if (Params.item.CountMode == 1)
                {

                    StatusHistoryStat_BLL status_bll = new StatusHistoryStat_BLL();
                    list = status_bll.StatusHistoryStatGet(UserID, TenantID, Params.item);
                    status_bll.CloseConnection();
                }
                else
                {
                    StatusHistoryStat_BLL status_bll = new StatusHistoryStat_BLL();
                    List<StatusHistoryStatList> history = new List<StatusHistoryStatList>();
                    StatusHistoryStatListParam listParams = new StatusHistoryStatListParam();

                    listParams.DateFrom = Params.item.DateFrom;
                    listParams.DateTo = Params.item.DateTo;
                    listParams.AttribID = Params.item.AttribID;
                    listParams.DeviceID = Params.item.DeviceID;
                    listParams.DeviceModelID = Params.item.DeviceModelID;
                    listParams.DeviceTypeID = Params.item.DeviceTypeID;
                    listParams.LocationID = Params.item.LocationID;
                    listParams.MultiAttribStateID = Params.item.MultiAttribStateID;
                    listParams.SiteID = Params.item.SiteID;

                    history = status_bll.StatusHistoryStatListGet(UserID, TenantID, listParams);
                    status_bll.CloseConnection();

                    list = Stats.GetStats(history, Params.item);
                }

                Params.item.ChartType = 1;
                result.LineChart = Charts.ChartStatusHistory(list, Params.item);

                Params.item.ChartType = 2;
                result.PieChart = Charts.ChartStatusHistory(list, Params.item);

                //if (Params.CountMode == 2) // paging
                //{
                totalCount = list.Count;
                totalPages = (int)(Math.Ceiling((float)totalCount / (float)pageSize));
                listPage = list.Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();
                listPage = listPage.Select(c => { c.TotalCount = totalCount; c.TotalPages = totalPages; return c; }).ToList();
                count = listPage.Sum(x => x.Count);
                total.AlarmDescr = "";
                total.Count = count;
                listPage.Add(total);
                list = listPage;
                //}

                result.Data = list;

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL StatusHistoryStat.StatusHistoryStat: " + e.Message, "StatusHistoryStatGet", "StatusHistoryStat", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatusHistoryStat.StatusHistoryStat: " + e.Message, "StatusHistoryStatGet", "StatusHistoryStat", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("StatusHistoryStatChartGet")]
        public HttpResponseMessage StatusHistoryStatChartGet(statusHistoryStatParam Params)
        {
            try
            {
                int UserID, TenantID;
                Params.item.PageSize = 0;
                Params.item.PageNumber = 0;
                List<StatusHistoryStat> result;
                int OrigTimeMode = Params.item.TimeMode;


                if (!DF.CheckNumbersStr(Params.item.LocationID) ||
                    !DF.CheckNumbersStr(Params.item.SiteID) ||
                    !DF.CheckNumbersStr(Params.item.MultiAttribStateID) ||
                    !DF.CheckNumbersStr(Params.item.DeviceID) ||
                    !DF.CheckNumbersStr(Params.item.DeviceModelID) ||
                    !DF.CheckNumbersStr(Params.item.DeviceTypeID) ||
                    !DF.CheckNumbersStr(Params.item.AttribID))
                    return Request.CreateResponse(HttpStatusCode.OK, -1);

                UserID = Params.UserID;
                TenantID = Params.TenantID;

                if (Params.item.CountMode == 1)
                {
                    StatusHistoryStat_BLL status_bll = new StatusHistoryStat_BLL();
                    result = status_bll.StatusHistoryStatGet(UserID, TenantID, Params.item);
                    status_bll.CloseConnection();
                }
                else
                {
                    StatusHistoryStat_BLL status_bll = new StatusHistoryStat_BLL();
                    List<StatusHistoryStatList> history = new List<StatusHistoryStatList>();
                    StatusHistoryStatListParam listParams = new StatusHistoryStatListParam();

                    listParams.DateFrom = Params.item.DateFrom;
                    listParams.DateTo = Params.item.DateTo;
                    listParams.AttribID = Params.item.AttribID;
                    listParams.DeviceID = Params.item.DeviceID;
                    listParams.DeviceModelID = Params.item.DeviceModelID;
                    listParams.DeviceTypeID = Params.item.DeviceTypeID;
                    listParams.LocationID = Params.item.LocationID;
                    listParams.MultiAttribStateID = Params.item.MultiAttribStateID;
                    listParams.SiteID = Params.item.SiteID;

                    history = status_bll.StatusHistoryStatListGet(UserID, TenantID, listParams);
                    status_bll.CloseConnection();

                    result = Stats.GetStats(history, Params.item);
                }

                //////////////////////////////////////////////////////////////////////////

                if (Params.item.ChartType == 0)
                {
                    List<String> ChartList = new List<String>();
                    Params.item.ChartType = 1;
                    ChartList.Add(Charts.ChartStatusHistory(result, Params.item));

                    Params.item.ChartType = 2;
                    ChartList.Add(Charts.ChartStatusHistory(result, Params.item));
                    return Request.CreateResponse(HttpStatusCode.OK, ChartList);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, Charts.ChartStatusHistory(result, Params.item));
                }
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL StatusHistoryStat.StatusHistoryStatChartGet: " + e.Message, "StatusHistoryStatChartGet", "StatusHistoryStat", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatusHistoryStat.StatusHistoryStatChartGet: " + e.Message, "StatusHistoryStatChartGet", "StatusHistoryStat", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}