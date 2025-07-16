using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Web;
using System.Web.Http;
using Landscape.LogController;

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("AlarmCommands")]
    public class AlarmCommadsController : ApiController
    {
        [HttpGet, Route("AlarmCommandsGet/{SiteID}/{DeviceID}/{AttribID}/{MultiAttribStateID}/{PageNumber}/{PageSize}/{TenantID}")]
        public HttpResponseMessage AlarmCommandsGet(int SiteID, int DeviceID, int AttribID, int MultiAttribStateID, int PageNumber, int PageSize, int TenantID)
        {
            try
            {
                List<AlarmsCommand> result;
                AlarmCommands_BLL command_bll = new AlarmCommands_BLL();
                result = command_bll.AlarmCommandsGet(TenantID,SiteID, DeviceID, AttribID, MultiAttribStateID, PageNumber,  PageSize);
                command_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AlarmCommandsUpd")]
        public HttpResponseMessage AlarmCommandsUpd(AlarmsCommand Item)
        {
            try
            {
                Int32 result;
                AlarmCommands_BLL AlarmCommands_bll = new AlarmCommands_BLL();
                result = AlarmCommands_bll.AlarmCommandsUpd(Item);
                AlarmCommands_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("AlarmCommandsDel/{AlarmCommandsID}")]
        public HttpResponseMessage AlarmCommandsDel(int AlarmCommandsID)
        {
            try
            {
                Int32 result;
                AlarmCommands_BLL AlarmCommands_bll = new AlarmCommands_BLL();
                result = AlarmCommands_bll.AlarmCommandsDel(AlarmCommandsID);
                AlarmCommands_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

    }
}