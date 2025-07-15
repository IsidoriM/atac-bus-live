using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Landscape.Bridge.Helpers;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("PageItem")]
    public class PageItemController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("PageItemGet/{PageID}/{PageItemParentID}")]
        public HttpResponseMessage PageItemGetAsync(int PageID, int PageItemParentID)
        {
            string command = core.getUrl($"PageItem/PageItemGet/{PageID.ToString()}/{PageItemParentID.ToString()}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpPost, Route("PageItemUpd")]
        public HttpResponseMessage PageItemUpdAsync(PageItem Item)
        {
            StringContent parameter = core.Content<PageItem>(Item);
            string command = core.getUrl("PageItem/PageItemUpd");
            return this.CallPost(command, parameter);
        }

        [CustomAuthorize]
        [HttpGet, Route("PageItemDel/{PageItemID}")]
        public HttpResponseMessage PageItemDelAsync(int PageItemID)
        {
            string command = core.getUrl($"PageItem/PageItemDel/{PageItemID.ToString()}");
            return this.CallGet(command);
        }
    }
}
