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
        catch (Exception e)
        {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
        }

        }
    }
}