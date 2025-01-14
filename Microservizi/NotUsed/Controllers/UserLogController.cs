using System;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

namespace Landscape.NotUsed.Controllers
{
    [RoutePrefix("UserLog")]
    public class UserLogController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("UserLogGet")]
        public HttpResponseMessage UserLogGet(UserLogGetParam Params)
        {
            try
            {
                List<UserLog> result;
                UserLog_BLL UserLog_bll = new UserLog_BLL();
                Params.DateTo = Params.DateTo.Date + new TimeSpan(23, 59, 59);
                result = UserLog_bll.UserLogGet(Global.GetCurrentUserID(this), Global.GetCurrentTenantID(this), Params);
                UserLog_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL UserLog.UserLogGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR UserLog.UserLogGet: " + e.Message);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}