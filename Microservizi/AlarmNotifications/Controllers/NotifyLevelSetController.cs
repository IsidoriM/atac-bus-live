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

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyLevelSet")]
    public class NotifyLevelSetController : ApiController
    {
        [HttpGet, Route("NotifyLevelSetGet/{NotifyLevelSetID}/{DeviceID}/{SiteID}/{LocationID}/{PageNumber}/{PageSize}/{DeviceName}/{MultiAttribName}/{UserID}")]
        public HttpResponseMessage NotifyLevelSetGet(int NotifyLevelSetID, int DeviceID, int SiteID, int LocationID, int PageNumber, int PageSize, String DeviceName, String MultiAttribName, int UserID)
        {
            try
            {
                List<NotifyLevelSet> result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetGet(UserID, NotifyLevelSetID, DeviceID, SiteID, LocationID, PageNumber, PageSize, DF.Str(DeviceName), DF.Str(MultiAttribName));
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("NotifyEdgeDeviceGet")]
        public HttpResponseMessage NotifyEdgeDeviceGet()
        {
            try
            {
                List<NotifyEdgeDevice> result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyEdgeDeviceGet();
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("NotifyEdgeUsersGet/{NotifyGroupID}")]
        public HttpResponseMessage NotifyEdgeUsersGet(int NotifyGroupID)
        {
            try
            {
                List<NotifyEdgeUser> result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyEdgeUsersGet(NotifyGroupID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("NotifyLevelSetUpd")]
        public HttpResponseMessage NotifyLevelSetUpd(NotifyLevelSet Item)
        {
            try
            {
                Int32 result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetUpd(Item);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("NotifyLevelSetChk")]
        public HttpResponseMessage NotifyLevelSetChk(NotifyLevelSet Item)
        {
            try
            {
                Int32 result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetChk(Item);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("NotifyLevelSetDel/{NotifyLevelSetID}")]
        public HttpResponseMessage NotifyLevelSetDel(int NotifyLevelSetID)
        {
            try
            {
                Int32 result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetDel(NotifyLevelSetID);
                NotifyLevel_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("NotifyLevelSetFill/{DefaultLevelID}")]
        public HttpResponseMessage NotifyLevelSetFill(int DefaultLevelID)
        {
            try
            {
                Int32 result;
                NotifyLevelSet_BLL NotifyLevel_bll = new NotifyLevelSet_BLL();
                result = NotifyLevel_bll.NotifyLevelSetFill(DefaultLevelID);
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