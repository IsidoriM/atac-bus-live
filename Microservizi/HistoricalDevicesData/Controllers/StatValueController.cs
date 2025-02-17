using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.LogController;

namespace Landscape.HistoricalDevicesData.Controllers
{
    [RoutePrefix("StatValue")]
    public class StatValueController : ApiController
    {
        static Object l = new object();

        [HttpPost, Route("StatValueGet")]
        public HttpResponseMessage StatValueGet(statValueParam Params)
        {
            try
            {
                int UserID = Params.UserID;
                int TenantID = Params.TenantID;
                StatValueResult result = new StatValueResult();
                List<StatValue> list = new List<StatValue>();
                StatValue_BLL statvalue_bll = new StatValue_BLL();

                result.RequestID = Params.item.RequestID;
                Params.item.DateStart = Params.item.DateStart.Date;
                Params.item.DateEnd = Params.item.DateEnd.Date;

                if (Params.item.ForDevicePage)
                {

                    Params.item.DateStart = DateTime.Now.AddHours(-3);
                    Params.item.DateEnd = DateTime.Now;
                    Params.item.PageNumber = 0;
                    Params.item.GroupMode = 6;
                    Params.item.FunctMode = 1;
                    Params.item.ChartMode = 1;
                    Params.item.ValueMin = 99999999;
                    Params.item.ValueMax = 99999999;
                }
                else
                {
                    Params.item.DateEnd = Params.item.DateEnd + new TimeSpan(23, 59, 59);
                }


                list = statvalue_bll.StatValueGet(UserID, TenantID, Params.item);
                statvalue_bll.CloseConnection();

                if (Params.item.ChartMode == 1)
                {
                    result.Data = new List<StatValue>();
                    result.Count = list.Count;
                    result.LineChart = Charts.ChartStatValue(list, Params.item);
                }
                else
                {
                    result.Count = list.Count > 0 ? list[0].TotalCount : 0;
                    result.Data = list;
                    result.LineChart = "";
                }

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL StatValue.StatValueGet: " + e.Message, "StatValueGet", "StatValue", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatValue.StatValueGet: " + e.Message, "StatValueGet", "StatValue", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}