using CallBridge;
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
using System.Web;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AreaDevice")]
    public class AreaDeviceController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("AreaDeviceGet/{AreaDeviceID}/{PageNumber}/{PageSize}/{AreaName}/{DeviceName}")]
        public HttpResponseMessage AreaDeviceGetAsync(int AreaDeviceID, int PageNumber, int PageSize, String AreaName, String DeviceName)
        {
            try
            {
                string command = core.getUrl($"AreaDevice/AreaDeviceGet/{AreaDeviceID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{AreaName}/{DeviceName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AreaDeviceUpd")]
        public HttpResponseMessage AreaDeviceUpdAsync(AreaDevice Item)
        {
            try
            {
                StringContent parameter = core.Content<AreaDevice>(Item);
                string command = core.getUrl("AreaDevice/AreaDeviceUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AreaDeviceDel/{AreaDeviceID}")]
        public HttpResponseMessage AreaDeviceDelAsync(int AreaDeviceID)
        {
            try
            {
                string command = core.getUrl($"AreaDevice/AreaDeviceDel/{AreaDeviceID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}