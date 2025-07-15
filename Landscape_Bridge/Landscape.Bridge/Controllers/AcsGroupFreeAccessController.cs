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
    [RoutePrefix("AcsGroupFreeAccess")]
    public class AcsGroupFreeAccessController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGroupFreeAccessGet/{AcsGroupFreeAccessID}/{AcsGateGroupID}/{AcsTimeID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsGroupFreeAccessGetAsync(int AcsGroupFreeAccessID, int AcsGateGroupID, int AcsTimeID, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"AcsGroupFreeAccess/AcsGroupFreeAccessGet/{AcsGroupFreeAccessID.ToString()}/{AcsGateGroupID.ToString()}/{AcsTimeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


        }

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpPost, Route("AcsGroupFreeAccessUpd")]
        //public HttpResponseMessage AcsGroupFreeAccessUpdAsync(AcsGroupFreeAccess Item)
        //{
        //    acsGroupFreeAccess acs = new acsGroupFreeAccess()
        //    {
        //        item = Item,
        //        UserID = Global.GetCurrentUserID(this),
        //        RoleID = Global.GetCurrentRoleID(this),
        //        TenantID = Global.GetCurrentTenantID(this),
        //    };
        //    StringContent parameter = core.Content<acsGroupFreeAccess>(acs);
        //    string command = core.getUrl("AcsGroupFreeAccess/AcsGroupFreeAccessUpd");
        //    return this.CallPost(command, parameter);
        //}

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpGet, Route("AcsGroupFreeAccessDel/{AcsGroupFreeAccessID}")]
        //public HttpResponseMessage AcsGroupFreeAccessDelAsync(int AcsGroupFreeAccessID)
        //{
        //    int TenantID = Global.GetCurrentTenantID(this);
        //    string command = core.getUrl($"AcsGroupFreeAccess/AcsGroupFreeAccessDel/{AcsGroupFreeAccessID.ToString()}/{TenantID.ToString()}");
        //    return this.CallGet(command);
        //}
    }
}
