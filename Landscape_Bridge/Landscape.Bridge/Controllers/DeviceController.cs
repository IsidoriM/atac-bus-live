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
            try
            {
                int UserID = Global.GetCurrentUserID(this);

                if (Global.AllTenantsEnabled(this))
                    UserID = -1;

                string command = core.getUrl($"Device/DeviceGet/{DeviceID}/{DeviceClassID}/{SiteID}/{LocationID}/{DeviceBrandID}/{DeviceTypeID}/{DeviceModelID}/{DeviceName}/{DeviceTypeName}/{DeviceSerialNumb}/{PageNumber}/{PageSize}/{UserID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

        [Authorize(Roles = "Admin, Operator")]
		[HttpPost, Route("DeviceUpd")]
		public HttpResponseMessage DeviceUpdAsync(Device Item)
        {
            try
            {
                device acs = new device()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };

                if (Global.AllTenantsEnabled(this))
                    acs.UserID = -1;

                StringContent parameter = core.Content<device>(acs);
                string command = core.getUrl("Device/DeviceUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("DevicePosUpd/{DeviceID}/{DevicePlanPosX}/{DevicePlanPosY}/{IsSubPlan}")]
        public HttpResponseMessage DevicePosUpdAsync(int DeviceID, int DevicePlanPosX, int DevicePlanPosY, bool IsSubPlan)
        {
            try
            {
                string command = core.getUrl($"Device/DevicePosUpd/{DeviceID.ToString()}/{DevicePlanPosX.ToString()}/{DevicePlanPosY.ToString()}/{IsSubPlan.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           

        }

        [Authorize(Roles = "Admin, System, Operator")]
        [HttpGet, Route("DeviceModelSet/{DeviceID}/{DeviceModelID}")]
        public HttpResponseMessage DeviceModelSetAsync(int DeviceID, int DeviceModelID)
        {

            try
            {
                string command = core.getUrl($"Device/DeviceModelSet/{DeviceID.ToString()}/{DeviceModelID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("DeviceLinkUpd/{DeviceID}/{DeviceLinkID}")]
        public HttpResponseMessage DeviceLinkUpdAsync(int DeviceID, int DeviceLinkID)
        {
            try
            {
                string command = core.getUrl($"Device/DeviceLinkUpd/{DeviceID.ToString()}/{DeviceLinkID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles= "Admin, Operator")]
		[HttpGet, Route("DeviceDel/{DeviceID}")]
		public HttpResponseMessage DeviceDelAsync(int DeviceID)
		{
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"Device/DeviceDel/{DeviceID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("DeviceFilterGet")]
        public HttpResponseMessage DeviceFilterGet(DeviceFilter param)
        {
            try
            {
                DeviceFilterRequest request = new DeviceFilterRequest()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<DeviceFilterRequest>(request);

                string command = core.getUrl("Device/DeviceFilterGet");

                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           

        }
    }
}