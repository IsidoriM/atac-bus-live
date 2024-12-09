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
    [RoutePrefix("Page")]
    public class PageController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PageGet/{PageID}/{DeviceID}/{LocationID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage PageGetAsync(int PageID, int DeviceID, int LocationID, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"Page/PageGet/{PageID.ToString()}/{DeviceID.ToString()}/{LocationID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PageDeviceNavGet/{DeviceID}/{SameModel}")]
        public HttpResponseMessage PageDeviceNavGetAsync(int DeviceID, bool SameModel)
        {
            int UserID = Global.GetCurrentUserID(this);
            int TenantID = Global.GetCurrentTenantID(this);

            string command = core.getUrl($"Page/PageDeviceNavGet/{DeviceID.ToString()}/{SameModel.ToString()}/{UserID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PageLocationGet/{PageID}")]
        public HttpResponseMessage PageLocationGetAsync(int PageID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Page/PageLocationGet/{PageID.ToString()}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("PageUpd")]
        public HttpResponseMessage PageUpdAsync(Page Item)
        {
            StringContent parameter = core.Content<Page>(Item);
            string command = core.getUrl("Page/PageUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("PageDel/{PageID}")]
        public HttpResponseMessage PageDelAsync(int PageID)
        {
            string command = core.getUrl($"Page/PageDel/{PageID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}
