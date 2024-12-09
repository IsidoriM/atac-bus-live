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
            string command = core.getUrl($"TreeNode/TreeNodeGet/{TreeNodeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceTypeName}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("TreeNodeGetParent/{ChildrenDeviceModelID}/{SiteID}")]
        public HttpResponseMessage TreeNodeGetParentAsync(int ChildrenDeviceModelID, int SiteID)
        {
            string command = core.getUrl($"TreeNode/TreeNodeGetParent/{ChildrenDeviceModelID.ToString()}/{SiteID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("TreeNodeUpd")]
        public HttpResponseMessage TreeNodeUpdAsync(TreeNode Item)
        {
            StringContent parameter = core.Content<TreeNode>(Item);
            string command = core.getUrl("TreeNode/TreeNodeUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("TreeNodeDel/{TreeNodeID}")]
        public HttpResponseMessage TreeNodeDelAsync(int TreeNodeID)
        {
            string command = core.getUrl($"TreeNode/TreeNodeDel/{TreeNodeID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("TreeNodeChkAdd/{TreeNodeDeviceTypeID}/{TreeNodeParentDeviceTypeID}")]
        public HttpResponseMessage TreeNodeChkAddAsync(int TreeNodeDeviceTypeID, int TreeNodeParentDeviceTypeID)
        {
            string command = core.getUrl($"TreeNode/TreeNodeChkAdd/{TreeNodeDeviceTypeID.ToString()}/{TreeNodeParentDeviceTypeID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}