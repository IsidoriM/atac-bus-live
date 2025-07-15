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
    [RoutePrefix("AcsTime")]
    public class AcsTimeController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsTimeGet/{AcsTimeID}/{AcsTimeName}/{AcsTimeHourStart}/{AcsTimeHourEnd}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsTimeGetAsync(int AcsTimeID, string AcsTimeName, string AcsTimeHourStart, string AcsTimeHourEnd,
            int PageNumber, int PageSize)
        {
            

            try
            {
                string command = core.getUrl($"AcsTime/AcsTimeGet/{AcsTimeID.ToString()}/{AcsTimeName}/{AcsTimeHourStart}/{AcsTimeHourEnd}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpPost, Route("AcsTimeUpd")]
        //public HttpResponseMessage AcsTimeUpdAsync(AcsTime Item)
        //{
        //    acsTime acs = new acsTime()
        //    {
        //        item = Item,
        //        UserID = Global.GetCurrentUserID(this),
        //        RoleID = Global.GetCurrentRoleID(this),
        //        TenantID = Global.GetCurrentTenantID(this),
        //    };

        //    StringContent parameter = core.Content<acsTime>(acs);
        //    string command = core.getUrl("AcsTime/AcsTimeUpd");
        //    return this.CallPost(command, parameter);
        //}

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpGet, Route("AcsTimeDel/{AcsTimeID}")]
        //public HttpResponseMessage AcsTimeDelAsync(int AcsTimeID)
        //{
        //    int UserID = Global.GetCurrentUserID(this);
        //    int RoleID = Global.GetCurrentRoleID(this);
        //    int TenantID = Global.GetCurrentTenantID(this);
        //    string command = core.getUrl($"AcsTime/AcsTimeDel/{AcsTimeID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
        //    return this.CallGet(command);
        //}
    }
}
