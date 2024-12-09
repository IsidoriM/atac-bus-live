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
            string command = core.getUrl($"AcsHoliday/AcsHolidayGet/{AcsHolidayID.ToString()}/{AcsHolidayName}/{AcsHolidayYear.ToString()}/{AcsHolidayMonth.ToString()}/{AcsHolidayDay.ToString()}/{SiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsHolidayUpd")]
        public HttpResponseMessage AcsHolidayUpdAsync(AcsHoliday Item)
        {
            acsHoliday acs = new acsHoliday()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<acsHoliday>(acs);
            string command = core.getUrl("AcsHoliday/AcsHolidayUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsHolidayDel/{AcsHolidayID}")]
        public HttpResponseMessage AcsHolidayDelAsync(int AcsHolidayID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"AcsHoliday/AcsHolidayDel/{AcsHolidayID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }


        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsHolidayNationalGet")]
        public HttpResponseMessage AcsHolidayNationalGetAsync()
        {
            string command = core.getUrl($"AcsHoliday/AcsHolidayNationalGet");
            return bridge.CallGet(command);
        }


    }
}
