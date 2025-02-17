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
    [RoutePrefix("PageItem")]
    public class PageItemController : ApiController
    {
        // [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PageItemGet/{PageID}/{PageItemParentID}")]
        public HttpResponseMessage PageItemGet(int PageID, int PageItemParentID)
        {
            try
            {
                List<PageItem> result;
                PageItem_BLL PageItem_bll = new PageItem_BLL();
                result = PageItem_bll.PageItemGet(PageID, PageItemParentID);
                PageItem_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL PageItem.PageItemGet: " + e.Message, "PageItemGet", "PageItem", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PageItem.PageItemGet: " + e.Message, "PageItemGet", "PageItem", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("PageItemUpd")]
        public HttpResponseMessage PageItemUpd(PageItem Item)
        {
            try
            {
                Int32 result;
                PageItem_BLL PageItem_bll = new PageItem_BLL();
                result = PageItem_bll.PageItemUpd(Item);
                PageItem_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL PageItem.PageItemUpd: " + e.Message, "PageItemUpd", "PageItem", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PageItem.PageItemUpd: " + e.Message, "PageItemUpd", "PageItem", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("PageItemDel/{PageItemID}")]
        public HttpResponseMessage PageItemDel(int PageItemID)
        {
            try
            {
                Int32 result;
                PageItem_BLL PageItem_bll = new PageItem_BLL();
                result = PageItem_bll.PageItemDel(PageItemID);
                PageItem_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL PageItem.PageItemDel: " + e.Message, "PageItemDel", "PageItem", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR PageItem.PageItemDel: " + e.Message, "PageItemDel", "PageItem", "Landscape.Automation", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
