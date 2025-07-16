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

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyLevelSet")]
    public class NotifyLevelSetController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("NotifyLevelSetGet/{NotifyLevelSetID}/{DeviceID}/{SiteID}/{LocationID}/{PageNumber}/{PageSize}/{DeviceName}/{MultiAttribName}")]
        public HttpResponseMessage NotifyLevelSetGetAsync(int NotifyLevelSetID, int DeviceID, int SiteID, int LocationID, int PageNumber, int PageSize, String DeviceName, String MultiAttribName)
        {
            try
            {
                string command = core.getUrl($"NotifyLevelSet/NotifyLevelSetGet/{NotifyLevelSetID.ToString()}/{DeviceID.ToString()}/{SiteID.ToString()}/{LocationID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceName}/{MultiAttribName}/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("NotifyEdgeDeviceGet")]
        public HttpResponseMessage NotifyEdgeDeviceGetAsync()
        {
            try
            {
                string command = core.getUrl($"NotifyLevelSet/NotifyEdgeDeviceGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "System")]
        [CustomAuthorize]
        [HttpGet, Route("NotifyEdgeUsersGet/{NotifyGroupID}")]
        public HttpResponseMessage NotifyEdgeUsersGetAsync(int NotifyGroupID)
        {
            

            try
            {
                string command = core.getUrl($"NotifyLevelSet/NotifyEdgeUsersGet/{NotifyGroupID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator")]
        [CustomAuthorize]
        [HttpPost, Route("NotifyLevelSetUpd")]
        public HttpResponseMessage NotifyLevelSetUpdAsync(NotifyLevelSet Item)
        {
            

            try
            {
                StringContent parameter = core.Content<NotifyLevelSet>(Item);
                string command = core.getUrl("NotifyLevelSet/NotifyLevelSetUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpPost, Route("NotifyLevelSetChk")]
        public HttpResponseMessage NotifyLevelSetChkAsync(NotifyLevelSet Item)
        {
            

            try
            {
                StringContent parameter = core.Content<NotifyLevelSet>(Item);
                string command = core.getUrl("NotifyLevelSet/NotifyLevelSetChk");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpGet, Route("NotifyLevelSetDel/{NotifyLevelSetID}")]
        public HttpResponseMessage NotifyLevelSetDelAsync(int NotifyLevelSetID)
        {
           

            try
            {
                string command = core.getUrl($"NotifyLevelSet/NotifyLevelSetDel/{NotifyLevelSetID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpGet, Route("NotifyLevelSetFill/{DefaultLevelID}")]
        public HttpResponseMessage NotifyLevelSetFillAsync(int DefaultLevelID)
        {
            try
            {
                string command = core.getUrl($"NotifyLevelSet/NotifyLevelSetFill/{DefaultLevelID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}