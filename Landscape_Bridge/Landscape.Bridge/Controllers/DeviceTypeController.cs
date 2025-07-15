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
    [RoutePrefix("DeviceType")]
    public class DeviceTypeController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("DeviceTypeGet/{DeviceTypeID}/{PageNumber}/{PageSize}/{DeviceTypeName}")]
        public HttpResponseMessage DeviceTypeGetAsync(int DeviceTypeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            string command = core.getUrl($"DeviceType/DeviceTypeGet/{DeviceTypeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceTypeName}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpGet, Route("StatValueDeviceTypeGet")]
        public HttpResponseMessage StatValueDeviceTypeGetAsync()
        {
            string command = core.getUrl($"DeviceType/StatValueDeviceTypeGet");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpPost, Route("DeviceTypeUpd")]
        public HttpResponseMessage DeviceTypeUpdAsync(DeviceType Item)
        {
            StringContent parameter = core.Content<DeviceType>(Item);
            string command = core.getUrl("DeviceType/DeviceTypeUpd");
            return this.CallPost(command, parameter);
        }

        [CustomAuthorize]
        [HttpGet, Route("DeviceTypeDel/{DeviceTypeID}")]
        public HttpResponseMessage DeviceTypeDelAsync(int DeviceTypeID)
        {
            string command = core.getUrl($"DeviceType/DeviceTypeDel/{DeviceTypeID.ToString()}");
            return this.CallGet(command);
        }
    }
}