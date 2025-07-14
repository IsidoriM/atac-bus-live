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
    [RoutePrefix("AcsAuthCategoryGroup")]
    public class AcsAuthCategoryGroupController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsAuthCategoryGroupGet/{AcsAuthCategoryGroupID}/{AcsGateGroupID}/{AcsCategoryID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsAuthCategoryGroupGet(int AcsAuthCategoryGroupID, int AcsGateGroupID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"AcsAuthCategoryGroup/AcsAuthCategoryGroupGet/{AcsAuthCategoryGroupID.ToString()}/{AcsGateGroupID.ToString()}/{AcsCategoryID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsAuthCategoryGroupUpd")]
        public HttpResponseMessage AcsAuthCategoryGroupUpd(AcsAuthCategoryGroup Item)
        {
            try
            {
                acsAuthCategoryGroup acs = new acsAuthCategoryGroup()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };

                StringContent parameter = core.Content<acsAuthCategoryGroup>(acs);
                string command = core.getUrl("AcsAuthCategoryGroup/AcsAuthCategoryGroupUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }
    }
}
