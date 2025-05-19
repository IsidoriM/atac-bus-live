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
using CallingClasses;
using Landscape.DB.DML.PersonFilter;
using Landscape.DB.DML.DeviceFilter;

namespace Landscape.Server.Controllers
{
	[RoutePrefix("Device")]
	public class DeviceController : ApiController
	{
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("DeviceGet/{DeviceID}/{DeviceClassID}/{SiteID}/{LocationID}/{DeviceBrandID}/{DeviceTypeID}/{DeviceModelID}/{DeviceName}/{DeviceTypeName}/{DeviceSerialNumb}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage DeviceGetAsync(   int DeviceID,
                                                int DeviceClassID,
                                                int SiteID,
                                                int LocationID,
                                                int DeviceBrandID,
                                                int DeviceTypeID,
                                                int DeviceModelID,
                                                String DeviceName,
                                                String DeviceTypeName,
                                                String DeviceSerialNumb,
                                                int PageNumber,
                                                int PageSize)
		{
            int UserID = Global.GetCurrentUserID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"Device/DeviceGet/{DeviceID.ToString()}/{DeviceClassID.ToString()}/{SiteID.ToString()}/{LocationID.ToString()}/{DeviceBrandID.ToString()}/{DeviceTypeID.ToString()}/{DeviceModelID.ToString()}/{DeviceName}/{DeviceTypeName}/{DeviceSerialNumb}/{PageNumber.ToString()}/{PageSize.ToString()}/{ UserID.ToString()}/{ TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
		[HttpPost, Route("DeviceUpd")]
		public HttpResponseMessage DeviceUpdAsync(Device Item)
        {
            device acs = new device()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<device>(acs);
            string command = core.getUrl("Device/DeviceUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("DevicePosUpd/{DeviceID}/{DevicePlanPosX}/{DevicePlanPosY}/{IsSubPlan}")]
        public HttpResponseMessage DevicePosUpdAsync(int DeviceID, int DevicePlanPosX, int DevicePlanPosY, bool IsSubPlan)
        {
            string command = core.getUrl($"Device/DevicePosUpd/{DeviceID.ToString()}/{DevicePlanPosX.ToString()}/{DevicePlanPosY.ToString()}/{IsSubPlan.ToString()}");
            return bridge.CallGet(command);

        }

        [Authorize(Roles = "Admin, System, Operator")]
        [HttpGet, Route("DeviceModelSet/{DeviceID}/{DeviceModelID}")]
        public HttpResponseMessage DeviceModelSetAsync(int DeviceID, int DeviceModelID)
        {
            string command = core.getUrl($"Device/DeviceModelSet/{DeviceID.ToString()}/{DeviceModelID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("DeviceLinkUpd/{DeviceID}/{DeviceLinkID}")]
        public HttpResponseMessage DeviceLinkUpdAsync(int DeviceID, int DeviceLinkID)
        {
            string command = core.getUrl($"Device/DeviceLinkUpd/{DeviceID.ToString()}/{DeviceLinkID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles= "Admin, Operator")]
		[HttpGet, Route("DeviceDel/{DeviceID}")]
		public HttpResponseMessage DeviceDelAsync(int DeviceID)
		{
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"Device/DeviceDel/{DeviceID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("DeviceFilterGet")]
        public HttpResponseMessage DeviceFilterGet(DeviceFilter param)
        {
            DeviceFilterRequest request = new DeviceFilterRequest()
            {
                Param = param,
                UserID = Global.GetCurrentUserID(this)
            };

            StringContent parameter = core.Content<DeviceFilterRequest>(request);

            string command = core.getUrl("Device/DeviceFilterGet");

            return bridge.CallPost(command, parameter);

        }
    }
}