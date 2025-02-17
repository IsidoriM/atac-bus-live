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

namespace Landscape.Streaming.Controllers
{
    [RoutePrefix("ViewLayoutRect")]
    public class ViewLayoutRectController : ApiController
    {
        [HttpGet, Route("ViewLayoutRectGet/{ViewLayoutRectID}")]
        public HttpResponseMessage ViewLayoutRectGet(int ViewLayoutRectID)
        {
            try
            {
                List<ViewLayoutRect> result;
                ViewLayoutRect_BLL ViewLayoutRect_bll = new ViewLayoutRect_BLL();
                result = ViewLayoutRect_bll.ViewLayoutRectGet(ViewLayoutRectID);
                ViewLayoutRect_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ViewLayoutRect.ViewLayoutRectGet: " + e.Message, "ViewLayoutRectGet", "ViewLayoutRect", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ViewLayoutRect.ViewLayoutRectGet: " + e.Message, "ViewLayoutRectGet", "ViewLayoutRect", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        ////[AllowAnonymous] //[Authorize(Roles = "Admin")]
        //[HttpPost, Route("ViewLayoutRectUpd")]
        //public HttpResponseMessage ViewLayoutRectUpd(ViewLayoutRect Item)
        //{
        //    try
        //    {
        //        Int32 result;
        //        ViewLayoutRect_BLL ViewLayoutRect_bll = new ViewLayoutRect_BLL();
        //        result = ViewLayoutRect_bll.ViewLayoutRectUpd(Item);
        //        ViewLayoutRect_bll.CloseConnection();
        //        return Request.CreateResponse(HttpStatusCode.OK, result);
        //    }
        //    catch (SqlException e)
        //    {
        //        Log.WriteError("ERROR SQL ViewLayoutRect.ViewLayoutRectUpd: " + e.Message);

        //        if (ONE_Config.DebugMode)
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        //    }
        //    catch (Exception e)
        //    {
        //        Log.WriteError("ERROR ViewLayoutRect.ViewLayoutRectUpd: " + e.Message);

        //        if (ONE_Config.DebugMode)
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        //    }

        //}

        ////[AllowAnonymous] //[Authorize(Roles = "Admin")]
        //[HttpGet, Route("ViewLayoutRectDel/{ViewLayoutRectID}")]
        //public HttpResponseMessage ViewLayoutRectDel(int ViewLayoutRectID)
        //{
        //    try
        //    {
        //        Int32 result;
        //        ViewLayoutRect_BLL ViewLayoutRect_bll = new ViewLayoutRect_BLL();
        //        result = ViewLayoutRect_bll.ViewLayoutRectDel(ViewLayoutRectID);
        //        ViewLayoutRect_bll.CloseConnection();
        //        return Request.CreateResponse(HttpStatusCode.OK, result);
        //    }
        //    catch (SqlException e)
        //    {
        //        Log.WriteError("ERROR SQL ViewLayoutRect.ViewLayoutRectDel: " + e.Message);

        //        if (ONE_Config.DebugMode)
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        //    }
        //    catch (Exception e)
        //    {
        //        Log.WriteError("ERROR ViewLayoutRect.ViewLayoutRectDel: " + e.Message);

        //        if (ONE_Config.DebugMode)
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        //    }

        //}


    }
}