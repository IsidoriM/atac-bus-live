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
using System.Web.UI.WebControls.WebParts;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsAuthBadgeGroup")]
    public class AcsAuthBadgeGroupController : ApiController
    {
        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpGet, Route("AcsAuthBadgeGroupGet/{AcsAuthBadgeGroupID}/{AcsBadgeID}/{AcsGateGroupID}/{PageNumber}/{PageSize}")]
        //public HttpResponseMessage AcsAuthBadgeGroupGet(int AcsAuthBadgeGroupID, int AcsBadgeID, int AcsGateGroupID, int PageNumber, int PageSize)
        //{
        //    int TenantID = -1;
        //    string command = core.getUrl($"AcsAuthBadgeGroup/AcsAuthBadgeGroupGet/{AcsAuthBadgeGroupID.ToString()}/{AcsBadgeID.ToString()}/{AcsGateGroupID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{TenantID.ToString()}");
        //    return bridge.CallGet(command);
        //}

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpPost, Route("AcsAuthBadgeGroupUpd")]
        //public HttpResponseMessage AcsAuthBadgeGroupUpd(AcsAuthBadgeGroup Item)
        //{
        //    acsAuthBadgeGroup acs = new acsAuthBadgeGroup()
        //    {
        //        item = Item,
        //        UserID = Global.GetCurrentUserID(this),
        //        RoleID = Global.GetCurrentRoleID(this),
        //        TenantID = Global.GetCurrentTenantID(this),
        //    };
        //    StringContent parameter = core.Content<acsAuthBadgeGroup>(acs);
        //    string command = core.getUrl("AcsAuthBadgeGroup/AcsAuthBadgeGroupUpd");
        //    return bridge.CallPost(command, parameter);
        //}

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpGet, Route("AcsAuthBadgeGroupDel/{AcsAuthBadgeGroupID}")]
        //public HttpResponseMessage AcsAuthBadgeGroupDel(int AcsAuthBadgeGroupID)
        //{
        //    int TenantID = Global.GetCurrentTenantID(this);
        //    string command = core.getUrl($"AcsAuthBadgeGroup/AcsEventGet/{AcsAuthBadgeGroupID.ToString()}/{TenantID.ToString()}");
        //    return bridge.CallGet(command);
        //}


    }
}
