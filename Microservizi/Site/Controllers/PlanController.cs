using System;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.WebSite;
using Landscape.LogController;

namespace Landscape.Placement.Controllers
{
    [RoutePrefix("Plan")]
    public class PlanController : ApiController
    {
        [HttpGet, Route("PlanGet/{PlanID}/{SiteID}/{PageNumber}/{PageSize}/{PlanName}/{SiteName}/{UserID}")]
        public HttpResponseMessage PlanGet(int PlanID, int SiteID, int PageNumber, int PageSize, String PlanName, String SiteName, int UserID)
        {
            try
            {
                List<Plan> result;
                Plan_BLL plan_bll = new Plan_BLL();
                result = plan_bll.PlanGet(UserID, PlanID, SiteID, PageNumber, PageSize, DF.Str(PlanName), DF.Str(SiteName));
                plan_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Plan.PlanGet: " + e.Message, "PlanGet", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Plan.PlanGet: " + e.Message, "PlanGet", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("PlanImgGet/{PlanID}/{SiteID}/{UserID}")]
        public HttpResponseMessage PlanImgGet(int PlanID, int SiteID, int UserID)
        {
            try
            {
                List<Plan> result;
                Plan_BLL plan_bll = new Plan_BLL();
                result = plan_bll.PlanImgGet(UserID, PlanID, SiteID);

                plan_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Plan.PlanImgGet: " + e.Message, "PlanImgGet", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Plan.PlanImgGet: " + e.Message, "PlanImgGet", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("PlanThumbGet/{PlanID}/{SiteID}/{UserID}")]
        public HttpResponseMessage PlanThumbGet(int PlanID, int SiteID, int UserID)
        {
            try
            {
                List<Plan> result;
                Plan_BLL plan_bll = new Plan_BLL();
                result = plan_bll.PlanThumbGet(UserID, PlanID, SiteID);

                plan_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Plan.PlanThumbGet: " + e.Message, "PlanThumbGet", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Plan.PlanThumbGet: " + e.Message, "PlanThumbGet", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("PlanUpd")]
        public HttpResponseMessage PlanUpd(plan Item)
        {
            try
            {
                Int32 result;
                Plan_BLL plan_bll = new Plan_BLL();

                try
                {
                    Item.item.PlanThumb = ImageProc.Resize(Item.item.PlanImage, 500, 0, 80, Item.item.PlanFileName.Contains(".svg"));
                }
                catch
                {
                    return Request.CreateResponse(HttpStatusCode.OK, -2);
                }

                LoggerOperator lo = new LoggerOperator(
                    Item.item.PlanID.HasValue ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                    LoggerOperator.Entity.PLAN,
                    Item.UserID, Item.RoleID, Item.TenantID,
                    plan_bll);
                if (Item.item.PlanID.HasValue && Item.item.PlanID.Value == 0)
                    Item.item.PlanID = null;

                if (Item.item.PlanID.HasValue) lo.SetOldValue(Item.item.PlanID.Value);

                result = plan_bll.PlanUpd(Item.item);

                lo.SetNewValue(result);
                lo.StoreLog();

                plan_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Plan.PlanUpd: " + e.Message, "PlanUpd", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Plan.PlanUpd: " + e.Message, "PlanUpd", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("PlanDel/{PlanID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage PlanDel(int PlanID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                Int32 result;
                Plan_BLL plan_bll = new Plan_BLL();

                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.PLAN,
                    UserID, RoleID, TenantID,
                    plan_bll); lo.SetOldValue(PlanID);

                result = plan_bll.PlanDel(PlanID);

                lo.StoreLog();

                plan_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Plan.PlanDel: " + e.Message, "PlanDel", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Plan.PlanDel: " + e.Message, "PlanDel", "Plan", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}