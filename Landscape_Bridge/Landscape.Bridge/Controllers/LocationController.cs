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
using System.Linq;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using CallingClasses;
using Landscape.DB.DML.AcsGateGroupFilter;
using Landscape.DB.DML.LocationFilter;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Location")]
    public class LocationController : ApiController
    {

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("LocationAdminGet/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}/{PageNumber}/{PageSize}/{LocationName}")]
        public HttpResponseMessage LocationAdminGetAsync(int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Location/LocationAdminGet/{LocationID.ToString()}/{ParentLocationID.ToString()}/{SiteID.ToString()}/{PlanID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{LocationName}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("LocationGet/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}/{PageNumber}/{PageSize}/{LocationName}")]
        public HttpResponseMessage LocationGetAsync(int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);

                if (Global.AllTenantsEnabled(this))
                    UserID = -1;

                string command = core.getUrl($"Location/LocationGet/{LocationID.ToString()}/{ParentLocationID.ToString()}/{SiteID.ToString()}/{PlanID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{LocationName}/{UserID.ToString()}/{RoleID.ToString()}/{-1}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("LocationGetByTenant/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}/{PageNumber}/{PageSize}/{LocationName}/{TenantID}")]
        public HttpResponseMessage LocationGetByTenantGet(int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName, int TenantID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"Location/LocationGet/{LocationID.ToString()}/{ParentLocationID.ToString()}/{SiteID.ToString()}/{PlanID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{LocationName}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("LocationUserGet")]
        public HttpResponseMessage LocationUserGetAsync()
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Location/LocationUserGet/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("LocationInfoGet/{LocationID}/{GetThumbs}")]
        public HttpResponseMessage LocationInfoGetAsync(int LocationID, int GetThumbs)
        {
            try
            {
                string command = core.getUrl($"Location/LocationInfoGet/{LocationID}/{GetThumbs}/{Global.GetCurrentUserID(this)}/-1");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("LocationInfoByTenantGet/{LocationID}/{GetThumbs}/{TenantID}")]
        public HttpResponseMessage LocationInfoByTenantGet(int LocationID, int GetThumbs, int TenantID)
        {
            try
            {
                string command = core.getUrl($"Location/LocationInfoGet/{LocationID}/{GetThumbs}/{Global.GetCurrentUserID(this)}/{TenantID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("LocationPlanThumbGet/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}")]
        public HttpResponseMessage LocationPlanThumbGetAsync(int LocationID, int ParentLocationID, int SiteID, int PlanID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Location/LocationPlanThumbGet/{LocationID.ToString()}/{ParentLocationID.ToString()}/{SiteID.ToString()}/{PlanID.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("LocationPlanImageGet/{LocationID}/{SiteID}/{PlanID}")]
        public HttpResponseMessage LocationPlanImageGetAsync(int LocationID, int SiteID, int PlanID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Location/LocationPlanImageGet/{LocationID.ToString()}/{SiteID.ToString()}/{PlanID.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("LocationUpd")]
        public HttpResponseMessage LocationUpdAsync(Location Item)
        {
            try
            {
                location acs = new location()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<location>(acs);
                string command = core.getUrl("Location/LocationUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("LocationTenantGet/{LocationID}")]
        public HttpResponseMessage LocationTenantGetAsync(int LocationID)
        {
            try
            {
                string command = core.getUrl($"Location/LocationTenantGet/{LocationID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("LocationDel/{LocationID}")]
        public HttpResponseMessage LocationDelAsync(int LocationID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"Location/LocationDel/{LocationID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }


        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("LocationFilterGet")]
        public HttpResponseMessage LocationFilterGet(LocationFilter param)
        {
            try
            {
                LocationFilterRequest request = new LocationFilterRequest()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<LocationFilterRequest>(request);

                string command = core.getUrl("Location/LocationFilterGet");

                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           

        }
    }
}