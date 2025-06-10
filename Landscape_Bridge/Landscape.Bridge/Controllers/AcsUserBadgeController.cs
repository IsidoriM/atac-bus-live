using CallBridge;
using CallingClasses;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsBadgeFilter;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsUserBadge")]
    public class AcsUserBadgeController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsUserBadgeGet/{AcsUserBadgeID}/{AcsUserID}/{AcsBadgeID}/{AcsUserBadgeDateStart}" +
            "/{AcsUserBadgeDateEnd}/{AcsUserBadgeActive}/{AcsUserBadgeOffline}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserBadgeGetAsync(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserBadgeDateStart,
            string AcsUserBadgeDateEnd, bool? AcsUserBadgeActive, bool? AcsUserBadgeOffline, int PageNumber, int PageSize)
        {
            string BadgeActive = (AcsUserBadgeActive == null) ? "null" : AcsUserBadgeActive.ToString().ToUpper();
            string BadgeOffline = (AcsUserBadgeActive == null) ? "null": AcsUserBadgeActive.ToString().ToUpper();
            string command = core.getUrl($"AcsUserBadge/AcsUserBadgeGet/{AcsUserBadgeID.ToString()}/{AcsUserID.ToString()}/{AcsBadgeID.ToString()}/{AcsUserBadgeDateStart}/{AcsUserBadgeDateEnd}/{BadgeActive}/{BadgeOffline}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsUserBadgeAssignmentGet/{AcsUserBadgeID}/{AcsUserID}/{AcsBadgeID}/{AcsUserName}/{AcsUserLastName}/{AcsUserFiscalCode}/" +
            "{AcsUserTenantID}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTenantID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserBadgeAssignmentGetAsync(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserName,
            string AcsUserLastName, string AcsUserFiscalCode, int AcsUserTenantID, string AcsBadgeCode, string AcsBadgeCode2, string AcsBadgeSN, int AcsBadgeTenantID, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"AcsUserBadge/AcsUserBadgeAssignmentGet/{AcsUserBadgeID.ToString()}/{AcsUserID.ToString()}/{AcsBadgeID.ToString()}/{AcsUserName}/{AcsUserLastName}/{AcsUserFiscalCode}/{AcsUserTenantID.ToString()}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTenantID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsUserBadgeUpd")]
        public HttpResponseMessage AcsUserBadgeUpdAsync(AcsUserBadge Item)
        {
            acsUserBadge acs = new acsUserBadge()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };

            StringContent parameter = core.Content<acsUserBadge>(acs);
            string command = core.getUrl("AcsUserBadge/AcsUserBadgeUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsUserBadgeDel/{AcsUserBadgeID}")]
        public HttpResponseMessage AcsUserBadgeDelAsync(int AcsUserBadgeID)
        {
            string command = core.getUrl($"AcsUserBadge/AcsUserBadgeDel/{AcsUserBadgeID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsUserBadgeFilterGet")]
        public HttpResponseMessage AcsUserBadgeFilterGet(AcsUserBadgeFilter param)
        {
            AcsUserBadgeFilterRequest request = new AcsUserBadgeFilterRequest()
            {
                Param = param,
                UserID = Global.GetCurrentUserID(this)
            };

            StringContent parameter = core.Content<AcsUserBadgeFilterRequest>(request);

            string command = core.getUrl("AcsUserBadge/AcsUserBadgeFilterGet");

            return bridge.CallPost(command, parameter);

        }
    }
}
