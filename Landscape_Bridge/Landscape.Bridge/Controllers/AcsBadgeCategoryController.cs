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
    [RoutePrefix("AcsBadgeCategory")]
    public class AcsBadgeCategoryController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeCategoryGet/{AcsBadgeCategoryID}/{AcsBadgeID}/{AcsCategoryID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsBadgeCategoryGet(int AcsBadgeCategoryID, int AcsBadgeID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"AcsBadgeCategory/AcsBadgeCategoryGet/{AcsBadgeCategoryID.ToString()}/{AcsBadgeID.ToString()}/{AcsCategoryID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeCategoryUpd")]
        public HttpResponseMessage AcsBadgeCategoryUpd(AcsBadgeCategory Item)
        {
            acsBadgeCategory acs = new acsBadgeCategory()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<acsBadgeCategory>(acs);
            string command = core.getUrl("AcsBadgeCategory/AcsBadgeCategoryUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeCategoryDel/{AcsBadgeCategoryID}")]
        public HttpResponseMessage AcsBadgeCategoryDel(int AcsBadgeCategoryID)
        {
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"AcsBadgeCategory/AcsBadgeCategoryDel/{AcsBadgeCategoryID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }


    }
}
