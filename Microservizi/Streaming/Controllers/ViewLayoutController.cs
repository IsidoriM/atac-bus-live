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
    [RoutePrefix("ViewLayout")]
    public class ViewLayoutController : ApiController
    {
        [HttpGet, Route("ViewLayoutGet/{ViewLayoutID}/{ViewLayoutName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage ViewLayoutGet(int ViewLayoutID, String ViewLayoutName, int PageNumber, int PageSize)
        {
            try
            {
                List<ViewLayout> result;
                ViewLayout_BLL ViewLayout_bll = new ViewLayout_BLL();
                result = ViewLayout_bll.ViewLayoutGet(ViewLayoutID, DF.Str(ViewLayoutName), PageNumber, PageSize);
                ViewLayout_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL ViewLayout.ViewLayoutGet: " + e.Message, "ViewLayoutGet", "ViewLayout", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR ViewLayout.ViewLayoutGet: " + e.Message, "ViewLayoutGet", "ViewLayout", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        ////[AllowAnonymous] //[Authorize(Roles = "Admin")]
        //[HttpPost, Route("ViewLayoutUpd")]
        //public HttpResponseMessage ViewLayoutUpd(ViewLayout Item)
        //{
        //    try
        //    {
        //        Int32 result;
        //        ViewLayout_BLL ViewLayout_bll = new ViewLayout_BLL();
        //        result = ViewLayout_bll.ViewLayoutUpd(Item);
        //        ViewLayout_bll.CloseConnection();
        //        return Request.CreateResponse(HttpStatusCode.OK, result);
        //    }
        //    catch (SqlException e)
        //    {
        //        Log.WriteError("ERROR SQL ViewLayout.ViewLayoutUpd: " + e.Message);

        //        if (ONE_Config.DebugMode)
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        //    }
        //    catch (Exception e)
        //    {
        //        Log.WriteError("ERROR ViewLayout.ViewLayoutUpd: " + e.Message);

        //        if (ONE_Config.DebugMode)
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        //    }

        //}

        ////[AllowAnonymous] //[Authorize(Roles = "Admin")]
        //[HttpGet, Route("ViewLayoutDel/{ViewLayoutID}")]
        //public HttpResponseMessage ViewLayoutDel(int ViewLayoutID)
        //{
        //    try
        //    {
        //        Int32 result;
        //        ViewLayout_BLL ViewLayout_bll = new ViewLayout_BLL();
        //        result = ViewLayout_bll.ViewLayoutDel(ViewLayoutID);
        //        ViewLayout_bll.CloseConnection();
        //        return Request.CreateResponse(HttpStatusCode.OK, result);
        //    }
        //    catch (SqlException e)
        //    {
        //        Log.WriteError("ERROR SQL ViewLayout.ViewLayoutDel: " + e.Message);

        //        if (ONE_Config.DebugMode)
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        //    }
        //    catch (Exception e)
        //    {
        //        Log.WriteError("ERROR ViewLayout.ViewLayoutDel: " + e.Message);

        //        if (ONE_Config.DebugMode)
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
        //    }

        //}


    }
}