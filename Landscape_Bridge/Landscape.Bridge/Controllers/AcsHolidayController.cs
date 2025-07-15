using CallBridge;
using CallingClasses;
using corespace;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsHoliday")]
    public class AcsHolidayController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsHolidayGet/{AcsHolidayID}/{AcsHolidayName}/{AcsHolidayYear}/{AcsHolidayMonth}/{AcsHolidayDay}/{SiteID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsHolidayGetAsync(int AcsHolidayID, string AcsHolidayName, int? AcsHolidayYear, int AcsHolidayMonth, int AcsHolidayDay, int SiteID, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"AcsHoliday/AcsHolidayGet/{AcsHolidayID.ToString()}/{AcsHolidayName}/{AcsHolidayYear.ToString()}/{AcsHolidayMonth.ToString()}/{AcsHolidayDay.ToString()}/{SiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsHolidayUpd")]
        public HttpResponseMessage AcsHolidayUpdAsync(AcsHoliday Item)
        {
            try
            {
                acsHoliday acs = new acsHoliday()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<acsHoliday>(acs);
                string command = core.getUrl("AcsHoliday/AcsHolidayUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsHolidayDel/{AcsHolidayID}")]
        public HttpResponseMessage AcsHolidayDelAsync(int AcsHolidayID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"AcsHoliday/AcsHolidayDel/{AcsHolidayID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }


        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsHolidayNationalGet")]
        public HttpResponseMessage AcsHolidayNationalGetAsync()
        {
            try
            {
                string command = core.getUrl($"AcsHoliday/AcsHolidayNationalGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }


    }
}
