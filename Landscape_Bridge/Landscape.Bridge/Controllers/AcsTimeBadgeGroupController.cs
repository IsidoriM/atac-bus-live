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
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsTimeBadgeGroup")]
    public class AcsTimeBadgeGroupController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsTimeBadgeGroupGet/{AcsTimeBadgeGroupID}/{AcsAuthBadgeGroupID}/{AcsTimeID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsTimeBadgeGroupGetAsync(int AcsTimeBadgeGroupID, int AcsAuthBadgeGroupID, int AcsTimeID, int PageNumber, int PageSize)
        {
            

            try
            {
                string command = core.getUrl($"AcsTimeBadgeGroup/AcsTimeBadgeGroupGet/{AcsTimeBadgeGroupID.ToString()}/{AcsAuthBadgeGroupID.ToString()}/{AcsTimeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpPost, Route("AcsTimeBadgeGroupUpd")]
        //public HttpResponseMessage AcsTimeBadgeGroupUpdAsync(AcsTimeBadgeGroup Item)
        //{
        //    acsTimeBadgeGroup acs = new acsTimeBadgeGroup()
        //    {
        //        item = Item,
        //        UserID = Global.GetCurrentUserID(this),
        //        RoleID = Global.GetCurrentRoleID(this)
        //    };
        //    StringContent parameter = core.Content<acsTimeBadgeGroup>(acs);
        //    string command = core.getUrl("AcsTimeBadgeGroup/AcsTimeBadgeGroupUpd");
        //    return this.CallPost(command, parameter);
        //}

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpGet, Route("AcsTimeBadgeGroupDel/{AcsTimeBadgeGroupID}")]
        //public HttpResponseMessage AcsTimeBadgeGroupDelAsync(int AcsTimeBadgeGroupID)
        //{
        //    int TenantID = Global.GetCurrentTenantID(this);
        //    string command = core.getUrl($"AcsTimeBadgeGroup/AcsTimeBadgeGroupDel/{AcsTimeBadgeGroupID.ToString()}/{TenantID.ToString()}");
        //    return this.CallGet(command);
        //}
    }
}
