using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("View")]
    public class ViewController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ViewGet/{ViewID}/{PageNumber}/{PageSize}/{ViewName}/{Patrol}")]
        public HttpResponseMessage ViewGet(int ViewID, int PageNumber, int PageSize, String ViewName, int Patrol)
        {
            try
            {
                List<View> result;
                View_BLL View_bll = new View_BLL();
                result = View_bll.ViewGet(ViewID, DF.Str(ViewName), PageNumber, PageSize, Patrol == 1);
                View_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL View.ViewGet: " + e.Message, "ViewGet", "View", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR View.ViewGet: " + e.Message, "ViewGet", "View", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("ViewUpd")]
        public HttpResponseMessage ViewUpd(View Item)
        {
            try
            {
                Int32 result;
                View_BLL View_bll = new View_BLL();
                result = View_bll.ViewUpd(Item);
                View_bll.CloseConnection();
                EventsHub.NotifyStreamChange();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL View.ViewUpd: " + e.Message, "ViewUpd", "View", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR View.ViewUpd: " + e.Message, "ViewUpd", "View", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("ViewDel/{ViewID}")]
        public HttpResponseMessage ViewDel(int ViewID)
        {
            try
            {
                Int32 result;
                View_BLL View_bll = new View_BLL();
                result = View_bll.ViewDel(ViewID);
                View_bll.CloseConnection();
                EventsHub.NotifyStreamChange();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL View.ViewDel: " + e.Message, "ViewDel", "View", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR View.ViewDel: " + e.Message, "ViewDel", "View", "Landscape.Bridge", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}