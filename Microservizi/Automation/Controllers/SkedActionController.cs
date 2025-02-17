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

namespace Landscape.Automation.Controllers
{
    [RoutePrefix("SkedAction")]
    public class SkedActionController : ApiController
    {

        [HttpGet, Route("SkedActionGet/{SkedActionID}/{SkedActionJobID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage SkedActionGet(int SkedActionID, int SkedActionJobID, int PageNumber, int PageSize)
        {
            try
            {
                List<SkedAction> result;
                SkedAction_BLL SkedAction_bll = new SkedAction_BLL();
                result = SkedAction_bll.SkedActionGet(SkedActionID, SkedActionJobID, PageNumber, PageSize);
                SkedAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL SkedAction.SkedActionGet: " + e.Message, "SkedActionGet", "SkedAction", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR SkedAction.SkedActionGet: " + e.Message, "SkedActionGet", "SkedAction", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("SkedActionUpd")]
        public HttpResponseMessage SkedActionUpd(SkedAction Item)
        {
            try
            {
                Int32 result;
                SkedAction_BLL SkedAction_bll = new SkedAction_BLL();
                result = SkedAction_bll.SkedActionUpd(Item);
                SkedAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL SkedAction.SkedActionUpd: " + e.Message, "SkedActionUpd", "SkedAction", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR SkedAction.SkedActionUpd: " + e.Message, "SkedActionUpd", "SkedAction", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("SkedActionDel/{SkedActionID}")]
        public HttpResponseMessage SkedActionDel(int SkedActionID)
        {
            try
            {
                Int32 result;
                SkedAction_BLL SkedAction_bll = new SkedAction_BLL();
                result = SkedAction_bll.SkedActionDel(SkedActionID);
                SkedAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL SkedAction.SkedActionDel: " + e.Message, "SkedActionDel", "SkedAction", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR SkedAction.SkedActionDel: " + e.Message, "SkedActionDel", "SkedAction", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}