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
    [RoutePrefix("DeviceModel")]
    public class DeviceModelController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("DeviceModelGet/{DeviceModelID}/{PageNumber}/{PageSize}/{DeviceModelName}")]
        public HttpResponseMessage DeviceModelGetAsync(int DeviceModelID, int PageNumber, int PageSize, String DeviceModelName)
        {
            string command = core.getUrl($"DeviceModel/DeviceModelGet/{DeviceModelID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceModelName}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("StatValueDeviceModelGet")]
        public HttpResponseMessage StatValueDeviceModelGetAsync()
        {
            string command = core.getUrl($"DeviceModel/StatValueDeviceModelGet");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("DeviceModelUpd")]
        public HttpResponseMessage DeviceModelUpdAsync(DeviceModel Item)
        {
            StringContent parameter = core.Content<DeviceModel>(Item);
            string command = core.getUrl("DeviceModel/DeviceModelUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("DeviceModelDel/{DeviceModelID}")]
        public HttpResponseMessage DeviceModelDelAsync(int DeviceModelID)
        {
            string command = core.getUrl($"DeviceModel/DeviceModelDel/{DeviceModelID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}