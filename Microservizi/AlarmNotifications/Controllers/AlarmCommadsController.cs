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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Command.AlarmCommandsGet: " + e.Message, "AlarmCommandsGet", "AlarmCommands", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Command.AlarmCommandsGet: " + e.Message, "AlarmCommandsGet", "AlarmCommands", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AlarmCommands.AlarmCommandsUpd: " + e.Message, "AlarmCommandsUpd", "AlarmCommands", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AlarmCommands.AlarmCommandsUpd: " + e.Message, "AlarmCommandsUpd", "AlarmCommands", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AlarmCommands.AlarmCommandsDel: " + e.Message, "AlarmCommandsDel", "AlarmCommands", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AlarmCommands.AlarmCommandsDel: " + e.Message, "AlarmCommandsDel", "AlarmCommands", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

    }
}