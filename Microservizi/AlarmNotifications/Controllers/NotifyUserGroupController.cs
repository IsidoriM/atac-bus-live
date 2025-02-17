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
    [RoutePrefix("NotifyUserGroup")]
    public class NotifyUserGroupController :ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, Operator")]
    [HttpGet, Route("NotifyUserGroupGet/{NotifyUserGroupID}/{NotifyUserID}/{NotifyGroupID}/{PageNumber}/{PageSize}")]
    public HttpResponseMessage NotifyUserGroupGet(int NotifyUserGroupID, int NotifyUserID, int NotifyGroupID,int PageNumber, int PageSize)
    {
        try
        {
            List<NotifyUserGroup> result;
            NotifyUserGroup_BLL NotifyUserGroup_bll = new NotifyUserGroup_BLL();
            result = NotifyUserGroup_bll.NotifyUserGroupGet(NotifyUserGroupID,NotifyUserID,NotifyGroupID, PageNumber, PageSize);
            NotifyUserGroup_bll.CloseConnection();
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }
        catch (SqlException e)
        {
            Log.WriteError("ERROR SQL NotifyUserGroup.NotifyUserGroupGet: " + e.Message, "NotifyUserGroupGet", "NotifyUserGroup", "Landscape.AlarmNotifications", e);

            if (ONE_Config.DebugMode)
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
            else
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        }
        catch (Exception e)
        {
            Log.WriteError("ERROR NotifyUserGroup.NotifyUserGroupGet: " + e.Message, "NotifyUserGroupGet", "NotifyUserGroup", "Landscape.AlarmNotifications", e);

            if (ONE_Config.DebugMode)
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
            else
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        }

    }
}
}