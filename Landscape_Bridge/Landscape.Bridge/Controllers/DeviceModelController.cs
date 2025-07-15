using CallBridge;
using corespace;
using Landscape.Bridge.Helpers;
using Landscape.DB.DML;
using System;
using System.Net.Http;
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
            string command = core.getUrl($"DeviceModel/DeviceModelGet/{DeviceModelID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceModelName}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpGet, Route("StatValueDeviceModelGet")]
        public HttpResponseMessage StatValueDeviceModelGetAsync()
        {
            string command = core.getUrl($"DeviceModel/StatValueDeviceModelGet");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpPost, Route("DeviceModelUpd")]
        public HttpResponseMessage DeviceModelUpdAsync(DeviceModel Item)
        {
            StringContent parameter = core.Content<DeviceModel>(Item);
            string command = core.getUrl("DeviceModel/DeviceModelUpd");
            return this.CallPost(command, parameter);
        }

        [CustomAuthorize]
        [HttpGet, Route("DeviceModelDel/{DeviceModelID}")]
        public HttpResponseMessage DeviceModelDelAsync(int DeviceModelID)
        {
            string command = core.getUrl($"DeviceModel/DeviceModelDel/{DeviceModelID.ToString()}");
            return this.CallGet(command);
        }
    }
}