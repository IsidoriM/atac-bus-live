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
        [HttpGet, Route("NotifyLevelGroupGet/{NotifyLevelID}/{UserID}")]
        public HttpResponseMessage NotifyLevelGroupGet(int NotifyLevelID, int UserID)
        {
            try
            {
                List<NotifyLevelGroup> result;
                NotifyLevelGroup_BLL NotifyLevel_bll = new NotifyLevelGroup_BLL();
                result = NotifyLevel_bll.NotifyLevelGroupGet(UserID, NotifyLevelID);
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