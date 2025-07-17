using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Page")]
    public class PageController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("PageGet/{PageID}/{DeviceID}/{LocationID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage PageGetAsync(int PageID, int DeviceID, int LocationID, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"Page/PageGet/{PageID.ToString()}/{DeviceID.ToString()}/{LocationID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PageDeviceNavGet/{DeviceID}/{SameModel}")]
        public HttpResponseMessage PageDeviceNavGetAsync(int DeviceID, bool SameModel)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Page/PageDeviceNavGet/{DeviceID.ToString()}/{SameModel.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [CustomAuthorize]
        [HttpGet, Route("PageLocationGet/{PageID}")]
        public HttpResponseMessage PageLocationGetAsync(int PageID)
        {
            

            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Page/PageLocationGet/{PageID.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }
            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


        }

        [CustomAuthorize]
        [HttpPost, Route("PageUpd")]
        public HttpResponseMessage PageUpdAsync(Page Item)
            {


                try
                {
                    StringContent parameter = core.Content<Page>(Item);
                    string command = core.getUrl("Page/PageUpd");
                    return this.CallPost(command, parameter);
                }
                catch (Exception e)
                {
                    return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
                }
            }

        [CustomAuthorize]
        [HttpGet, Route("PageDel/{PageID}")]
        public HttpResponseMessage PageDelAsync(int PageID)
        {
            try
            {
                string command = core.getUrl($"Page/PageDel/{PageID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}
