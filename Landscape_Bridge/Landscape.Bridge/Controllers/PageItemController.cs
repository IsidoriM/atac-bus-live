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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("PageItem")]
    public class PageItemController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PageItemGet/{PageID}/{PageItemParentID}")]
        public HttpResponseMessage PageItemGetAsync(int PageID, int PageItemParentID)
        {
            try
            {
                string command = core.getUrl($"PageItem/PageItemGet/{PageID.ToString()}/{PageItemParentID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("PageItemUpd")]
        public HttpResponseMessage PageItemUpdAsync(PageItem Item)
        {
           

            try
            {
                StringContent parameter = core.Content<PageItem>(Item);
                string command = core.getUrl("PageItem/PageItemUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("PageItemDel/{PageItemID}")]
        public HttpResponseMessage PageItemDelAsync(int PageItemID)
        {

            try
            {
                string command = core.getUrl($"PageItem/PageItemDel/{PageItemID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}
