using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using System.Linq;
using CallingClasses;
using Landscape.LogController;

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyGroup")]
    public class NotifyGroupController : ApiController
    {
        [HttpGet, Route("NotifyGroupGet/{PageNumber}/{PageSize}/{TenantID}")]
        public HttpResponseMessage NotifyGroupGet(int PageNumber, int PageSize, int TenantID)
        {
            try
            {
                List<NotifyGroup> result;
                NotifyGroup_BLL NotifyLevel_bll = new NotifyGroup_BLL();
                result = NotifyLevel_bll.NotifyGroupGet(TenantID, PageNumber, PageSize);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyGroup.NotifyGroupGet: " + e.Message, "NotifyGroupGet", "NotifyGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyGroup.NotifyGroupGet: " + e.Message, "NotifyGroupGet", "NotifyGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyLevelGroupGet/{NotifyLevelID}/{TenantID}")]
        public HttpResponseMessage NotifyLevelGroupGet(int NotifyLevelID, int TenantID)
        {
            try
            {
                List<NotifyLevelGroup> result;
                NotifyLevelGroup_BLL NotifyLevel_bll = new NotifyLevelGroup_BLL();
                result = NotifyLevel_bll.NotifyLevelGroupGet(TenantID, NotifyLevelID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyGroup.NotifyLevelGroupGet: " + e.Message, "NotifyLevelGroupGet", "NotifyGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyGroup.NotifyLevelGroupGet: " + e.Message, "NotifyLevelGroupGet", "NotifyGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("NotifyGroupUpd")]
        public HttpResponseMessage NotifyGroupUpd(notifyGroup_ALL Item)
        {

            int TenantID = Item.TenantID;

            NotifyGroup_BLL notifyGroup_bll = new NotifyGroup_BLL();
            var Tran = notifyGroup_bll.BeginTran();
            try
            {
                int result;
                result = 200;
                NotifyGroup nG = new NotifyGroup
                {
                    NotifyGroupName = Item.item.NotifyGroupName,
                    NotifyGroupID = Item.item.NotifyGroupID,
                    NotifyGroupDescr = Item.item.NotifyGroupDescr,

                };

                NotifyUserGroup_BLL NotifyUserGroup_bLL = new NotifyUserGroup_BLL();
                NotifyUserGroup_bLL.SetTran(Tran);

                result = notifyGroup_bll.NotifyGroupUpd(TenantID, nG);
                if (result > 0)
                {
                    var oldnug = NotifyUserGroup_bLL.NotifyUserGroupGet(0, 0, result, 0, 0);
                    if (oldnug != null && oldnug.Count > 0)
                    {
                        foreach (var item in oldnug.Where(x => !Item.item.NotifyUserIDs.Any(y => y == x.NotifyUserID)))
                        {
                            NotifyUserGroup_bLL.NotifyUserGroupDel(item.NotifyUserGroupID);
                        }
                    }

                    //AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                    //AcsUserBadge_bll.SetTran(Tran);
                    foreach (var userID in Item.item.NotifyUserIDs)
                    {
                        nG.NotifyGroupID = result;
                        NotifyUserGroup notifyUserGroup;
                        if (oldnug != null && oldnug.Count > 0 && oldnug.Any(x => userID == x.NotifyUserID))
                            notifyUserGroup = oldnug.First(x => userID == x.NotifyUserID);
                        else
                            notifyUserGroup = new NotifyUserGroup() { NotifyGroupID = result, NotifyUserID = userID, NotifyUserGroupID = 0 };
                        int resultUb = NotifyUserGroup_bLL.NotifyUserGroupUpd(TenantID, notifyUserGroup);
                        if (resultUb > 0)
                        {
                            if (Item.item.NotifyUserGroups_NotifyTime.TryGetValue(userID, out List<int> lTime))
                            {
                                NotifyUserGroupTime_BLL NotifyUserGroupTime_bll = new NotifyUserGroupTime_BLL();
                                NotifyUserGroupTime_bll.SetTran(Tran);
                                foreach (var time in lTime)
                                {
                                    NotifyUserGroupTime nugt = new NotifyUserGroupTime()
                                    {
                                        NotifyTimeID = time,
                                        NotifyUserGroupID = resultUb,
                                    };
                                    int resultBc = NotifyUserGroupTime_bll.NotifyGroupUserUpd(TenantID, nugt);
                                    if (resultBc > 0)
                                    {
                                    }
                                    else
                                    {
                                        NotifyUserGroupTime_bll.RollbackTran();
                                        NotifyUserGroupTime_bll.CloseConnection();
                                        return Request.CreateResponse(HttpStatusCode.OK, resultBc);
                                    }
                                };
                            }
                        }
                        else
                        {
                            notifyGroup_bll.RollbackTran();
                            notifyGroup_bll.CloseConnection();
                            return Request.CreateResponse(HttpStatusCode.OK, resultUb);
                        }
                    }

                    notifyGroup_bll.CommitTran();
                    notifyGroup_bll.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                else
                {
                    notifyGroup_bll.RollbackTran();
                    notifyGroup_bll.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }

            }
            catch (SqlException e)
            {
                notifyGroup_bll.RollbackTran();
                notifyGroup_bll.CloseConnection();
                Log.WriteError("ERROR SQL NotifyGroup.NotifyGroupUpd: " + e.Message, "NotifyGroupUpd", "NotifyGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                notifyGroup_bll.RollbackTran();
                notifyGroup_bll.CloseConnection();
                Log.WriteError("ERROR NotifyGroup.NotifyGroupUpd: " + e.Message, "NotifyGroupUpd", "NotifyGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("NotifyGroupDel/{NotifyGroupID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage NotifyGroupDel(int NotifyGroupID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                int result;
                NotifyGroup_BLL NotifyGroup_bll = new NotifyGroup_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_TIME,
                    UserID, RoleID, TenantID,
                    NotifyGroup_bll); lo.SetOldValue(NotifyGroupID);
                #endregion
                result = NotifyGroup_bll.NotifyGroupDel(NotifyGroupID);
                #region RDD LoggerOperator
                lo.StoreLog();
                #endregion
                NotifyGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyGroup.NotifyGroupDel: " + e.Message, "NotifyGroupDel", "NotifyGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyGroup.NotifyGroupDel: " + e.Message, "NotifyGroupDel", "NotifyGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}