using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using CallBridge;
using CallingClasses;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsUserBadgeDelivery")]
    public class AcsUserBadgeDeliveryController : ApiController
    {
        // GET: AcsUserBadgeDelivery
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsUserBadgeDeliveryGet/{TenantID}/{AcsUserBadgeDeliveryID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsUserName}/{AcsUserID}/{AcsUserLastName}/{AcsUserEmail}" +
            "/{AcsDeliveryToken}/{DateFrom}/{DateTo}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserBadgeDeliveryGetAsync(int TenantID, int AcsUserBadgeDeliveryID, int AcsBadgeID, string AcsBadgeCode, string AcsUserName,
            int AcsUserID, string AcsUserLastName, string AcsUserEmail, string AcsDeliveryToken, string DateFrom, string DateTo, int PageNumber, int PageSize)
        {
            string command = core.getUrl($"AcsUserBadgeDelivery/AcsUserBadgeDeliveryGet/{TenantID.ToString()}/{AcsUserBadgeDeliveryID.ToString()}/{AcsBadgeID.ToString()}/{AcsBadgeCode}/{AcsUserName}/{AcsUserID.ToString()}/{AcsUserLastName}/{AcsUserEmail}/{AcsDeliveryToken}/{DateFrom}/{DateTo}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [Route]
        [HttpGet, Route("AcsUserBadgeDeliveryGet/{AcsUserDeviceMobileInfo}/{AcsDeliveryToken}")]
        public HttpResponseMessage AcsUserBadgeDeliveryGetBadgeAsync(string AcsUserDeviceMobileInfo, string AcsDeliveryToken)
        {
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"AcsUserBadgeDelivery/AcsUserBadgeDeliveryGet/{AcsUserDeviceMobileInfo}/{AcsDeliveryToken}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsUserBadgeDeliveryUpd")]
        public HttpResponseMessage AcsUserBadgeDeliveryUpdAsync(AcsUserBadgeDelivery Item)
        {

            acsUserBadgeDelivery acs = new acsUserBadgeDelivery()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };

            StringContent parameter = core.Content<acsUserBadgeDelivery>(acs);
            string command = core.getUrl("AcsUserBadgeDelivery/AcsUserBadgeDeliveryUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsUserBadgeDeliveryDel/{AcsUserBadgeDeliveryID}")]
        public HttpResponseMessage AcsUserBadgeDeliveryDelAsync(int AcsUserBadgeDeliveryID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int TenantID = Global.GetCurrentTenantID(this);
            string command = core.getUrl($"AcsUserBadgeDelivery/AcsUserBadgeDeliveryDel/{AcsUserBadgeDeliveryID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}