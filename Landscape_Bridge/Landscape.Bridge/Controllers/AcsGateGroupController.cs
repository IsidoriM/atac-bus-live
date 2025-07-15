using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.AcsBadgeFilter;
using Landscape.DB.DML.AcsGateGroupFilter;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsGateGroup")]
    public class AcsGateGroupController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGateGroupGet/{AcsGateGroupID}/{AcsGateGroupName}/{AcsGateGroupLocationID}/{AcsGateGroupLocationName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsGateGroupGetAsync(int AcsGateGroupID, string AcsGateGroupName, int AcsGateGroupLocationID, string AcsGateGroupLocationName, int PageNumber, int PageSize)
        {

            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"AcsGateGroup/AcsGateGroupGet/{AcsGateGroupID.ToString()}/{AcsGateGroupName}/{AcsGateGroupLocationID.ToString()}/{AcsGateGroupLocationName}/{PageNumber.ToString()}/{PageSize.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsGateGroupUpd")]
        public HttpResponseMessage AcsGateGroupUpdAsync(AcsGateGroup Item)
        {
            
            try
            {
                acsGateGroup gateGroup = new acsGateGroup()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };

                StringContent parameter = core.Content<acsGateGroup>(gateGroup);
                string command = core.getUrl("AcsGateGroup/AcsGateGroupUpd");
                return this.CallPost(command, parameter);

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsGateGroupDel/{AcsGateGroupID}")]
        public HttpResponseMessage AcsGateGroupDelAsync(int AcsGateGroupID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"AcsGateGroup/AcsGateGroupDel/{AcsGateGroupID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsGateGroupFilterGet")]
        public HttpResponseMessage AcsGateGroupFilterGet(AcsGateGroupFilter param)
        {
           

            try
            {
                AcsGateGroupFilterRequest request = new AcsGateGroupFilterRequest()
                {
                    Param = param,
                    UserID = Global.GetCurrentUserID(this)
                };

                StringContent parameter = core.Content<AcsGateGroupFilterRequest>(request);

                string command = core.getUrl("AcsGateGroup/AcsGateGroupFilterGet");

                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}
