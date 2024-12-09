using CallBridge;
using CallingClasses;
using corespace;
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
    [RoutePrefix("AcsGateGroupDevice")]
    public class AcsGateGroupDeviceController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGateGroupDeviceGet/{AcsGateGroupDeviceID}/{DeviceID}/{AcsGateGroupID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsGateGroupDeviceGetAsync(int AcsGateGroupDeviceID, int DeviceID, int AcsGateGroupID, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"AcsGateGroupDevice/AcsGateGroupDeviceGet/{AcsGateGroupDeviceID.ToString()}/{DeviceID.ToString()}/{AcsGateGroupID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsGateGroupDeviceUpd")]
        public HttpResponseMessage AcsGateGroupDeviceUpdAsync(AcsGateGroupDevice Item)
        {
            acsGateGroupDevice acs = new acsGateGroupDevice()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<acsGateGroupDevice>(acs);
            string command = core.getUrl("AcsGateGroupDevice/AcsGateGroupDeviceUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGateGroupDeviceDel/{AcsGateGroupDeviceID}")]
        public HttpResponseMessage AcsGateGroupDeviceDelAsync(int AcsGateGroupDeviceID)
        {
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"AcsGateGroupDevice/AcsGateGroupDeviceDel/{AcsGateGroupDeviceID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }


    }
}
