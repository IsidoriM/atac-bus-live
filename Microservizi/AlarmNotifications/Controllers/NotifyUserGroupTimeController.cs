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
using System.Web;
using System.Web.Http;

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("NotifyUserGroupTime")]
    public class NotifyUserGroupTimeController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyUserGroupTimeGet/{NotifyUserID}/{NotifyGroupID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyUserGroupTimeGet( int NotifyUserID, int NotifyGroupID, int PageNumber, int PageSize)
        {
            try
            {
                List<NotifyUserGroupTime> result;
                NotifyUserGroupTime_BLL NotifyUserGroupTime_bll = new NotifyUserGroupTime_BLL();
                result = NotifyUserGroupTime_bll.NotifyUserGroupTimeGet(NotifyGroupID, NotifyUserID, PageNumber, PageSize);
                NotifyUserGroupTime_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL NotifyGroup.NotifyGroupGet: " + e.Message, "NotifyUserGroupTimeGet", "NotifyUserGroupTime", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR NotifyGroup.NotifyGroupGet: " + e.Message, "NotifyUserGroupTimeGet", "NotifyUserGroupTime", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}