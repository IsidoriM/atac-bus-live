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
    [RoutePrefix("AttribAssign")]
    public class AttribAssignController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AttribAssignGet/{AttribAssignID}/{PageNumber}/{PageSize}/{AttribName}/{DeviceTypeName}/{DeviceModelName}")]
        public HttpResponseMessage AttribAssignGetAsync(int AttribAssignID, int PageNumber, int PageSize, String AttribName, String DeviceTypeName, String DeviceModelName)
        {
            string command = core.getUrl($"AttribAssign/AttribAssignGet/{AttribAssignID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{AttribName}/{DeviceTypeName}/{DeviceModelName}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("AttribAssignDeviceModelGet/{DeviceModelID}/{HidePML}")]
        public HttpResponseMessage AttribAssignDeviceModelGetAsync(int DeviceModelID, int HidePML)
        {
            string command = core.getUrl($"AttribAssign/AttribAssignDeviceModelGet/{DeviceModelID.ToString()}/{HidePML.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("AttribAssignDeviceTypeGet/{DeviceTypeID}/{HidePML}")]
        public HttpResponseMessage AttribAssignDeviceTypeGetAsync(int DeviceTypeID, int HidePML)
        {
            string command = core.getUrl($"AttribAssign/AttribAssignDeviceTypeGet/{DeviceTypeID.ToString()}/{HidePML.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AttribAssignUpd")]
        public HttpResponseMessage AttribAssignUpdAsync(AttribAssign Item)
        {
            StringContent parameter = core.Content<AttribAssign>(Item);
            string command = core.getUrl("AttribAssign/AttribAssignUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AttribAssignDel/{AttribAssignID}")]
        public HttpResponseMessage AttribAssignDelAsync(int AttribAssignID)
        {
            string command = core.getUrl($"AttribAssign/AttribAssignDel/{AttribAssignID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}