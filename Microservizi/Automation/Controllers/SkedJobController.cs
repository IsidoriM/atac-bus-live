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

namespace Landscape.Automation.Controllers
{
    [RoutePrefix("SkedJob")]
    public class SkedJobController : ApiController
    {

        [HttpGet, Route("SkedJobGet/{SkedJobID}/{SkedJobSiteID}/{SkedJobName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage SkedJobGet(int SkedJobID, int SkedJobSiteID, String SkedJobName, int PageNumber, int PageSize)
        {
            try
            {
                List<SkedJob> result;
                SkedJob_BLL SkedJob_bll = new SkedJob_BLL();
                result = SkedJob_bll.SkedJobGet(SkedJobID, SkedJobSiteID, DF.Str(SkedJobName), PageNumber, PageSize);
                SkedJob_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL SkedJob.SkedJobGet: " + e.Message, "SkedJobGet", "SkedJob", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR SkedJob.SkedJobGet: " + e.Message, "SkedJobGet", "SkedJob", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("SkedDayJobGet/{SkedStartDate}/{SkedEndDate}/{SkedJobSiteID}")]
        public HttpResponseMessage SkedDayJobGet(String SkedStartDate, String SkedEndDate, int SkedJobSiteID)
        {
            try
            {
                List<SkedJob> result;
                SkedJob_BLL SkedJob_bll = new SkedJob_BLL();
                DateTime? DateStart = null;
                DateTime? DateEnd = null;

                if (DF.Dt(SkedStartDate) != null)
                {
                    DateStart = (DateTime)DF.Dt(SkedStartDate);
                    DateStart = new DateTime(((DateTime)DateStart).Year, ((DateTime)DateStart).Month, ((DateTime)DateStart).Day);
                }

                if (DF.Dt(SkedEndDate) != null)
                {
                    DateEnd = (DateTime)DF.Dt(SkedEndDate);
                    DateEnd = new DateTime(((DateTime)DateEnd).Year, ((DateTime)DateEnd).Month, ((DateTime)DateEnd).Day);
                    DateEnd = ((DateTime)DateEnd) + new TimeSpan(23, 59, 59);
                }

                result = SkedJob_bll.SkedDayJobGet(DateStart, DateEnd, SkedJobSiteID);
                SkedJob_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL SkedJob.SkedDayJobGet: " + e.Message, "SkedDayJobGet", "SkedJob", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR SkedJob.SkedDayJobGet: " + e.Message, "SkedDayJobGet", "SkedJob", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("SkedJobUpd")]
        public HttpResponseMessage SkedJobUpd(SkedJob Item)
        {
            try
            {
                Int32 result;
                SkedJob_BLL SkedJob_bll = new SkedJob_BLL();
                result = SkedJob_bll.SkedJobUpd(Item);
                SkedJob_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL SkedJob.SkedJobUpd: " + e.Message, "SkedJobUpd", "SkedJob", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR SkedJob.SkedJobUpd: " + e.Message, "SkedJobUpd", "SkedJob", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("SkedJobDel/{SkedJobID}")]
        public HttpResponseMessage SkedJobDel(int SkedJobID)
        {
            try
            {
                Int32 result;
                SkedJob_BLL SkedJob_bll = new SkedJob_BLL();
                result = SkedJob_bll.SkedJobDel(SkedJobID);
                SkedJob_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL SkedJob.SkedJobDel: " + e.Message, "SkedJobDel", "SkedJob", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR SkedJob.SkedJobDel: " + e.Message, "SkedJobDel", "SkedJob", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}