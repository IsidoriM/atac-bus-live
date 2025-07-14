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
            try
            {
                string command = core.getUrl($"AcsBadgeCategory/AcsBadgeCategoryGet/{AcsBadgeCategoryID}/{AcsBadgeID}/{AcsCategoryID}/{PageNumber}/{PageSize}/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsBadgeCategoryUpd")]
        public HttpResponseMessage AcsBadgeCategoryUpd(AcsBadgeCategory Item)
        {
            try
            {
                acsBadgeCategory acs = new acsBadgeCategory()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this),
                };
                StringContent parameter = core.Content<acsBadgeCategory>(acs);
                string command = core.getUrl("AcsBadgeCategory/AcsBadgeCategoryUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeCategoryDel/{AcsBadgeCategoryID}")]
        public HttpResponseMessage AcsBadgeCategoryDel(int AcsBadgeCategoryID)
        {
            try
            {
                string command = core.getUrl($"AcsBadgeCategory/AcsBadgeCategoryDel/{AcsBadgeCategoryID}/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }


    }
}
