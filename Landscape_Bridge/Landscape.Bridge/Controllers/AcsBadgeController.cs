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
        [HttpGet, Route("AcsBadgeGet/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTypeID}/{AcsBadgeTypeName}/{AcsBadgeClassificationID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsBadgeGetAsync(int AcsBadgeID, string AcsBadgeCode, string AcsBadgeCode2, string AcsBadgeSN, int AcsBadgeTypeID, string AcsBadgeTypeName, int AcsBadgeClassificationID, int PageNumber, int PageSize)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);

                if (Global.AllTenantsEnabled(this))
                    UserID = -1;

                string command = core.getUrl($"AcsBadge/AcsBadgeGet/{AcsBadgeID.ToString()}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTypeID}/{AcsBadgeTypeName}/{AcsBadgeClassificationID}/{PageNumber}/{PageSize}/{UserID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsBadgeExists/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}")]
        public HttpResponseMessage AcsBadgeExistsAsync(int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN)
        {
            try
            {
                string command = core.getUrl($"AcsBadge/AcsBadgeExists/{AcsBadgeID.ToString()}/{AcsBadgeCode}/{AcsBadgeSN}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeUpd")]
        public HttpResponseMessage AcsBadgeUpdAsync(AcsBadge Item)
        {
            try
            {
                acsBadge acs = new acsBadge()
                {
                    item = Item,
                    RoleID = Global.GetCurrentRoleID(this),
                    UserID = Global.GetCurrentUserID(this),
                };
                StringContent parameter = core.Content<acsBadge>(acs);
                string command = core.getUrl("AcsBadge/AcsBadgeUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgePendingUpdatesGet/{AcsBadgeID}")]
        public HttpResponseMessage AcsBadgePendingUpdatesGetAsync(int AcsBadgeID)
        {
            try
            {
                string command = core.getUrl($"AcsBadge/AcsBadgePendingUpdatesGet/{AcsBadgeID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("AcsBadgePendingUpdatesUpd/{AcsBadgeID}/{PendingUpdates}")]
        public HttpResponseMessage AcsBadgePendingUpdatesUpdAsync(int AcsBadgeID, int PendingUpdates)
        {
            try
            {
                string command = core.getUrl($"AcsBadge/AcsBadgePendingUpdatesUpd/{AcsBadgeID.ToString()}/{PendingUpdates.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return
                    e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeDel/{AcsBadgeID}")]
        public HttpResponseMessage AcsBadgeDelAsync(int AcsBadgeID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);

                string command = core.getUrl($"AcsBadge/AcsBadgeDel/{AcsBadgeID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        //[HttpPost, Route("AcsBadgeCSVUpload")]
        //public HttpResponseMessage AcsBadgeCSVUploadAsync(byte[] fileCsv)
        //{
        //    badgeCSVUpl acs = new badgeCSVUpl()
        //    {
        //        file = fileCsv,
        //        RoleID = Global.GetCurrentRoleID(this),
        //        TenantID = Global.GetCurrentTenantID(this),
        //        UserID = Global.GetCurrentUserID(this),
        //    };
        //    StringContent parameter = core.Content<badgeCSVUpl>(acs);
        //    string command = core.getUrl("AcsBadge/AcsBadgeCSVUpload");
        //    return this.CallPost(command, parameter);
        //}

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeFilterGet")]
        public HttpResponseMessage AcsBadgeFilterGet(AcsBadgeFilter param)
        {

            try
            {
                AcsBadgeFilterRequest request = new AcsBadgeFilterRequest()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<AcsBadgeFilterRequest>(request);

                string command = core.getUrl("AcsBadge/AcsBadgeFilterGet");

                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           

        }

    }
}
