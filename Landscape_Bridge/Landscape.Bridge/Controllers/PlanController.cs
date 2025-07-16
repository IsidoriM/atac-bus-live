using CallBridge;
using CallingClasses;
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
using System.Numerics;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using CallingClasses;
using Landscape.Bridge.Helpers;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("Plan")]
    public class PlanController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("PlanGet/{PlanID}/{SiteID}/{PageNumber}/{PageSize}/{PlanName}/{SiteName}")]
        public HttpResponseMessage PlanGetAsync(int PlanID, int SiteID, int PageNumber, int PageSize, String PlanName, String SiteName)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Plan/PlanGet/{PlanID.ToString()}/{SiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{PlanName}/{SiteName}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [CustomAuthorize]
        [HttpGet, Route("PlanImgGet/{PlanID}/{SiteID}")]
        public HttpResponseMessage PlanImgGetAsync(int PlanID, int SiteID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Plan/PlanImgGet/{PlanID.ToString()}/{SiteID.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PlanThumbGet/{PlanID}/{SiteID}")]
        public HttpResponseMessage PlanThumbGetAsync(int PlanID, int SiteID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Plan/PlanThumbGet/{PlanID.ToString()}/{SiteID.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


        }

        [CustomAuthorize]
        [HttpPost, Route("PlanUpd")]
        public HttpResponseMessage PlanUpdAsync(Plan Item)
        {
            try
            {
                plan acs = new plan()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<plan>(acs);
                string command = core.getUrl("Plan/PlanUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("PlanDel/{PlanID}")]
        public HttpResponseMessage PlanDelAsync(int PlanID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"Plan/PlanDel/{PlanID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}