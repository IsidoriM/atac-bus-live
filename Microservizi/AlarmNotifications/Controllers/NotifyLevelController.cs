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


namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyLevel")]
    public class NotifyLevelController : ApiController
    {
        [HttpGet, Route("NotifyLevelGet/{PageNumber}/{PageSize}/{UserID}")]
        public HttpResponseMessage NotifyLevelGet(int PageNumber, int PageSize, int UserID)
        {
            try
            {
                List<NotifyLevel> result;
                NotifyLevel_BLL NotifyLevel_bll = new NotifyLevel_BLL();
                result = NotifyLevel_bll.NotifyLevelGet(UserID, PageNumber, PageSize);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

        [HttpGet, Route("NotifyLevelInfoGet/{UserID}")]
        public HttpResponseMessage NotifyLevelInfoGet(int UserID)
        {
            try
            {
                List<NotifyLevelInfo> result;
                NotifyLevel_BLL NotifyLevel_bll = new NotifyLevel_BLL();
                result = NotifyLevel_bll.NotifyLevelInfoGet(UserID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}