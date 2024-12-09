using System;
using System.Web;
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
    [RoutePrefix("AreaDevice")]
    public class AreaDeviceController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AreaDeviceGet/{AreaDeviceID}/{PageNumber}/{PageSize}/{AreaName}/{DeviceName}")]
        public HttpResponseMessage AreaDeviceGetAsync(int AreaDeviceID, int PageNumber, int PageSize, String AreaName, String DeviceName)
        {
            string command = core.getUrl($"AreaDevice/AreaDeviceGet/{AreaDeviceID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{AreaName}/{DeviceName}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AreaDeviceUpd")]
        public HttpResponseMessage AreaDeviceUpdAsync(AreaDevice Item)
        {
            StringContent parameter = core.Content<AreaDevice>(Item);
            string command = core.getUrl("AreaDevice/AreaDeviceUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AreaDeviceDel/{AreaDeviceID}")]
        public HttpResponseMessage AreaDeviceDelAsync(int AreaDeviceID)
        {
            string command = core.getUrl($"AreaDevice/AreaDeviceDel/{AreaDeviceID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}