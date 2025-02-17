using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.Automation.Controllers
{
    [RoutePrefix("StatCount")]
    public class StatCountController : ApiController
    {

        [HttpGet, Route("StatCountGet/{StatCountID}/{StatCountEvent}/{StatCountDeviceID}/{StatCountAttributeID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage StatCountGet(int StatCountID, string StatCountEvent, int StatCountDeviceID, int StatCountAttributeID, int PageNumber, int PageSize)
        {
            try
            {
                List<StatCount> result;
                StatCount_BLL StatCount_bll = new StatCount_BLL();
                result = StatCount_bll.StatCountGet(StatCountID, DF.Str(StatCountEvent), StatCountDeviceID, StatCountAttributeID, PageNumber, PageSize);
                StatCount_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL StatCount.StatCountGet: " + e.Message, "StatCountGet", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatCount.StatCountGet: " + e.Message, "StatCountGet", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("StatCountUpd")]
        public HttpResponseMessage StatCountUpd(StatCount Item)
        {
            try
            {
                int result;
                StatCount_BLL StatCount_bll = new StatCount_BLL();
                result = StatCount_bll.StatCountUpd(Item);
                StatCount_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL StatCount.StatCountUpd: " + e.Message, "StatCountUpd", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatCount.StatCountUpd: " + e.Message, "StatCountUpd", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("StatCountEvent")]
        public HttpResponseMessage StatCountEvent(StatCount Item)
        {
            try
            {
                int result;
                StatCount_BLL StatCount_bll = new StatCount_BLL();
                result = StatCount_bll.StatCountEvent(Item);
                StatCount_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL StatCount.StatCountUpd: " + e.Message, "StatCountEvent", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatCount.StatCountUpd: " + e.Message, "StatCountEvent", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("StatCountDel/{StatCountID}")]
        public HttpResponseMessage StatCountDel(int StatCountID)
        {
            try
            {
                int result;
                StatCount_BLL StatCount_bll = new StatCount_BLL();
                result = StatCount_bll.StatCountDel(StatCountID);
                StatCount_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL StatCount.StatCountDel: " + e.Message, "StatCountDel", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatCount.StatCountDel: " + e.Message, "StatCountDel", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("StatCountRGet")]
        public HttpResponseMessage StatCountRGet(StatCountParam Params)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                StatCountResult result = new StatCountResult();
                List<StatCountR> list = new List<StatCountR>();
                StatCount_BLL statcount_bll = new StatCount_BLL();

                //result.RequestID = Params.RequestID;
                Params.DateStart = Params.DateStart.Date;
                Params.DateEnd = Params.DateEnd.Date;
                Params.DateEnd = Params.DateEnd + new TimeSpan(23, 59, 59);

                list = statcount_bll.StatCountRGet(Params);
                statcount_bll.CloseConnection();

                if (Params.ChartMode == 1)
                {
                    result.Data = new List<StatCountR>();
                    result.Count = list.Count;
                    //result.LineChart = Charts.ChartCountValue(list, Params);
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
                Log.WriteError("ERROR SQL StatCount.StatCountRGet: " + e.Message, "StatCountRGet", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR StatCount.StatCountRGet: " + e.Message, "StatCountRGet", "StatCount", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}
