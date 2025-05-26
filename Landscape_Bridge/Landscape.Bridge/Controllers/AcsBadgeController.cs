using CallBridge;
using CallingClasses;
using corespace;
using CsvHelper;
using CsvHelper.Configuration;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsBadgeFilter;
using Landscape.DB.DML.PersonFilter;
using Landscape.Server.Models.CSVModels;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.UI.WebControls.WebParts;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsBadge")]
    public class AcsBadgeController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsBadgeGet/{TenantID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTypeID}/{AcsBadgeTypeName}/{AcsBadgeClassificationID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsBadgeGetAsync(int TenantID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeCode2, string AcsBadgeSN, int AcsBadgeTypeID, string AcsBadgeTypeName, int AcsBadgeClassificationID, int PageNumber, int PageSize)
        {
            // int UserID = TenantID > 0 ? Global.GetCurrentUserID(this) : 0;
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"AcsBadge/AcsBadgeGet/{TenantID.ToString()}/{AcsBadgeID.ToString()}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTypeID}/{AcsBadgeTypeName}/{AcsBadgeClassificationID}/{PageNumber}/{PageSize}/{UserID}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsBadgeExists/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}")]
        public HttpResponseMessage AcsBadgeExistsAsync(int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN)
        {
            string command = core.getUrl($"AcsBadge/AcsBadgeExists/{AcsBadgeID.ToString()}/{AcsBadgeCode}/{AcsBadgeSN}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeUpd")]
        public HttpResponseMessage AcsBadgeUpdAsync(AcsBadge Item)
        {
            acsBadge acs = new acsBadge(){
                item = Item,
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
                UserID = Global.GetCurrentUserID(this),
            };
            StringContent parameter = core.Content<acsBadge>(acs);
            string command = core.getUrl("AcsBadge/AcsBadgeUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgePendingUpdatesGet/{AcsBadgeID}")]
        public HttpResponseMessage AcsBadgePendingUpdatesGetAsync(int AcsBadgeID)
        {
            string command = core.getUrl($"AcsBadge/AcsBadgePendingUpdatesGet/{AcsBadgeID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("AcsBadgePendingUpdatesUpd/{AcsBadgeID}/{PendingUpdates}")]
        public HttpResponseMessage AcsBadgePendingUpdatesUpdAsync(int AcsBadgeID, int PendingUpdates)
        {
            string command = core.getUrl($"AcsBadge/AcsBadgePendingUpdatesUpd/{AcsBadgeID.ToString()}/{PendingUpdates.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeDel/{AcsBadgeID}")]
        public HttpResponseMessage AcsBadgeDelAsync(int AcsBadgeID)
        {
            int UserID = Global.GetCurrentUserID(this);
            int RoleID = Global.GetCurrentRoleID(this);
            int TenantID = Global.GetCurrentTenantID(this);

            string command = core.getUrl($"AcsBadge/AcsBadgeDel/{AcsBadgeID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeCSVUpload")]
        public HttpResponseMessage AcsBadgeCSVUploadAsync(byte[] fileCsv)
        {
            badgeCSVUpl acs = new badgeCSVUpl()
            {
                file = fileCsv,
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
                UserID = Global.GetCurrentUserID(this),
            };
            StringContent parameter = core.Content<badgeCSVUpl>(acs);
            string command = core.getUrl("AcsBadge/AcsBadgeCSVUpload");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeFilterGet")]
        public HttpResponseMessage AcsBadgeFilterGet(AcsBadgeFilter param)
        {
            AcsBadgeFilterRequest request = new AcsBadgeFilterRequest()
            {
                Param = param,
                UserID = Global.GetCurrentUserID(this)
            };

            StringContent parameter = core.Content<AcsBadgeFilterRequest>(request);

            string command = core.getUrl("AcsBadge/AcsBadgeFilterGet");

            return bridge.CallPost(command, parameter);

        }

    }
}
