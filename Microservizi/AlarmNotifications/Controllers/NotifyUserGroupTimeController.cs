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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}