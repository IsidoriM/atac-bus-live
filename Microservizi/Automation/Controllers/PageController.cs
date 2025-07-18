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
    [RoutePrefix("Page")]
    public class PageController : ApiController
    {
        [HttpGet, Route("PageGet/{PageID}/{DeviceID}/{LocationID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage PageGet(int PageID, int DeviceID, int LocationID, int PageNumber, int PageSize)
        {
            try
            {
                List<Page> result;
                Page_BLL Page_bll = new Page_BLL();
                result = Page_bll.PageGet(PageID, DeviceID, LocationID, PageNumber, PageSize);
                Page_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("PageDeviceNavGet/{DeviceID}/{SameModel}")]
        public HttpResponseMessage PageDeviceNavGet(int DeviceID, bool SameModel)
        {
            try
            {
                List<StatusDevice> result;
                Page_BLL Page_bll = new Page_BLL();
                int UserID = Global.GetCurrentUserID(this);
                int TenantID = Global.GetCurrentTenantID(this);
                result = Page_bll.PageDeviceNavGet(DeviceID, SameModel, UserID);
                Page_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("PageLocationGet/{PageID}")]
        public HttpResponseMessage PageLocationGet(int PageID)
        {
            try
            {
                List<int> result;
                Page_BLL Page_bll = new Page_BLL();
                int UserID = Global.GetCurrentUserID(this);
                result = Page_bll.PageLocationGet(PageID);
                Page_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("PageUpd")]
        public HttpResponseMessage PageUpd(Page Item)
        {
            try
            {
                Int32 result;
                Page_BLL Page_bll = new Page_BLL();
                result = Page_bll.PageUpd(Item);
                Page_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("PageDel/{PageID}")]
        public HttpResponseMessage PageDel(int PageID)
        {
            try
            {
                Int32 result;
                Page_BLL Page_bll = new Page_BLL();
                result = Page_bll.PageDel(PageID);
                Page_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}
