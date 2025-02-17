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
    [RoutePrefix("NotifylevelGroup")]
    public class NotifyLevelGroupController : ApiController
    {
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
                Log.WriteError("ERROR SQL NotifylevelGroup.NotifyLevelGroupGet: " + e.Message, "NotifyLevelGroupGet", "NotifylevelGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifylevelGroup.NotifyLevelGroupGet: " + e.Message, "NotifyLevelGroupGet", "NotifylevelGroup", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}