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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}
