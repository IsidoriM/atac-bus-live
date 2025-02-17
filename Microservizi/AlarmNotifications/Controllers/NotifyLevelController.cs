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

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyLevel")]
    public class NotifyLevelController : ApiController
    {
        [HttpGet, Route("NotifyLevelGet/{PageNumber}/{PageSize}/{TenantID}")]
        public HttpResponseMessage NotifyLevelGet(int PageNumber, int PageSize, int TenantID)
        {
            try
            {
                List<NotifyLevel> result;
                NotifyLevel_BLL NotifyLevel_bll = new NotifyLevel_BLL();
                result = NotifyLevel_bll.NotifyLevelGet(TenantID, PageNumber, PageSize);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevel.NotifyLevelGet: " + e.Message, "NotifyLevelGet", "NotifyLevel", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevel.NotifyLevelGet: " + e.Message, "NotifyLevelGet", "NotifyLevel", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyLevelInfoGet/{TenantID}")]
        public HttpResponseMessage NotifyLevelInfoGet(int TenantID)
        {
            try
            {
                List<NotifyLevelInfo> result;
                NotifyLevel_BLL NotifyLevel_bll = new NotifyLevel_BLL();
                result = NotifyLevel_bll.NotifyLevelInfoGet(TenantID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevel.NotifyLevelInfoGet: " + e.Message, "NotifyLevelInfoGet", "NotifyLevel", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevel.NotifyLevelInfoGet: " + e.Message, "NotifyLevelInfoGet", "NotifyLevel", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("NotifyLevelUpd")]
        public HttpResponseMessage NotifyLevelUpd(notifyLevelUpdParam Item)
        {
            Int32 levelID, tenantID;
            SqlTransaction tran;
            NotifyLevel_BLL NotifyLevel_bll = null;
            NotifyLevelGroup_BLL notifyLevelGroup_BLL = null;

            try
            {
                NotifyLevel_bll = new NotifyLevel_BLL();
                notifyLevelGroup_BLL = new NotifyLevelGroup_BLL();
                tenantID = Item.TenantID;
                tran = NotifyLevel_bll.BeginTran();
                notifyLevelGroup_BLL.SetTran(tran);
                levelID = NotifyLevel_bll.NotifyLevelUpd(tenantID, Item.item);

                if (Item.item.NotifyLevelID > 0)
                    notifyLevelGroup_BLL.NotifyLevelGroupDelAll(tenantID, Item.item.NotifyLevelID);

                foreach (NotifyLevelGroupAddParam group in Item.item.Groups)
                {
                    if (notifyLevelGroup_BLL.NotifyLevelGroupAdd(tenantID, levelID, group) < 0)
                        throw new Exception("NotifyLevelGrouAdd WRONG RETURN VALUE");
                }

                NotifyLevel_bll.CommitTran();
                NotifyLevel_bll.CloseConnection();
                notifyLevelGroup_BLL.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, levelID);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevel.NotifyLevelUpd: " + e.Message, "NotifyLevelUpd", "NotifyLevel", "Landscape.AlarmNotifications", e);
                NotifyLevel_bll.RollbackTran();

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevel.NotifyLevelUpd: " + e.Message, "NotifyLevelUpd", "NotifyLevel", "Landscape.AlarmNotifications", e);
                NotifyLevel_bll.RollbackTran();

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyLevelDel/{NotifyLevelID}")]
        public HttpResponseMessage NotifyLevelDel(int NotifyLevelID)
        {
            try
            {
                Int32 result;
                NotifyLevel_BLL NotifyLevel_bll = new NotifyLevel_BLL();
                result = NotifyLevel_bll.NotifyLevelDel(NotifyLevelID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyLevel.NotifyLevelDel: " + e.Message, "NotifyLevelDel", "NotifyLevel", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyLevel.NotifyLevelDel: " + e.Message, "NotifyLevelDel", "NotifyLevel", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}