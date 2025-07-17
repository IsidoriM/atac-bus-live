using CallBridge;
using corespace;
using Landscape.Bridge.Helpers;
using Landscape.DB.DML;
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
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("DeviceModel")]
    public class DeviceModelController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("DeviceModelGet/{DeviceModelID}/{PageNumber}/{PageSize}/{DeviceModelName}")]
        public HttpResponseMessage DeviceModelGetAsync(int DeviceModelID, int PageNumber, int PageSize, String DeviceModelName)
        {
           

            try
            {
                string command = core.getUrl($"DeviceModel/DeviceModelGet/{DeviceModelID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceModelName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [CustomAuthorize]
        [HttpGet, Route("StatValueDeviceModelGet")]
        public HttpResponseMessage StatValueDeviceModelGetAsync()
        {
            try
            {
                string command = core.getUrl($"DeviceModel/StatValueDeviceModelGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin")]
        [CustomAuthorize]
        [HttpPost, Route("DeviceModelUpd")]
        public HttpResponseMessage DeviceModelUpdAsync(DeviceModel Item)
        {
            try
            {
                StringContent parameter = core.Content<DeviceModel>(Item);
                string command = core.getUrl("DeviceModel/DeviceModelUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


        }

        [Authorize(Roles = "Admin")]
        [CustomAuthorize]
        [HttpGet, Route("DeviceModelDel/{DeviceModelID}")]
        public HttpResponseMessage DeviceModelDelAsync(int DeviceModelID)
        {
            try
            {
                string command = core.getUrl($"DeviceModel/DeviceModelDel/{DeviceModelID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }
    }
}