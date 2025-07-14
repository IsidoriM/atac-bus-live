using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("TreeNode")]
    public class TreeNodeController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TreeNodeGet/{TreeNodeID}/{PageNumber}/{PageSize}/{DeviceTypeName}")]
        public HttpResponseMessage TreeNodeGetAsync(int TreeNodeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            try
            {
                string command = core.getUrl($"TreeNode/TreeNodeGet/{TreeNodeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceTypeName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TreeNodeGetParent/{ChildrenDeviceModelID}/{SiteID}")]
        public HttpResponseMessage TreeNodeGetParentAsync(int ChildrenDeviceModelID, int SiteID)
        {
            try
            {
                string command = core.getUrl($"TreeNode/TreeNodeGetParent/{ChildrenDeviceModelID.ToString()}/{SiteID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("TreeNodeUpd")]
        public HttpResponseMessage TreeNodeUpdAsync(TreeNode Item)
        {
            try
            {
                StringContent parameter = core.Content<TreeNode>(Item);
                string command = core.getUrl("TreeNode/TreeNodeUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("TreeNodeDel/{TreeNodeID}")]
        public HttpResponseMessage TreeNodeDelAsync(int TreeNodeID)
        {
            try
            {
                string command = core.getUrl($"TreeNode/TreeNodeDel/{TreeNodeID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("TreeNodeChkAdd/{TreeNodeDeviceTypeID}/{TreeNodeParentDeviceTypeID}")]
        public HttpResponseMessage TreeNodeChkAddAsync(int TreeNodeDeviceTypeID, int TreeNodeParentDeviceTypeID)
        {
            try
            {
                string command = core.getUrl($"TreeNode/TreeNodeChkAdd/{TreeNodeDeviceTypeID.ToString()}/{TreeNodeParentDeviceTypeID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}