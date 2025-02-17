using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.DeviceConfiguration.Controllers
{
    [RoutePrefix("TreeNode")]
    public class TreeNodeController : ApiController
    {
        [HttpGet, Route("TreeNodeGet/{TreeNodeID}/{PageNumber}/{PageSize}/{DeviceTypeName}")]
        public HttpResponseMessage TreeNodeGet(int TreeNodeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            try
            {
                List<TreeNode> result;
                TreeNode_BLL treenode_bll = new TreeNode_BLL();
                result = treenode_bll.TreeNodeGet(TreeNodeID, PageNumber, PageSize, DF.Str(DeviceTypeName));
                treenode_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TreeNode.TreeNodeGet: " + e.Message, "TreeNodeGet", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TreeNode.TreeNodeGet: " + e.Message, "TreeNodeGet", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TreeNodeGetParent/{ChildrenDeviceModelID}/{SiteID}")]
        public HttpResponseMessage TreeNodeGetParent(int ChildrenDeviceModelID, int SiteID)
        {
            try
            {
                List<Device> result;
                TreeNode_BLL treenode_bll = new TreeNode_BLL();
                result = treenode_bll.TreeNodeGetParent(ChildrenDeviceModelID, SiteID);
                treenode_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TreeNode.TreeNodeGetChildren: " + e.Message, "TreeNodeGetParent", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TreeNode.TreeNodeGetChildren: " + e.Message, "TreeNodeGetParent", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("TreeNodeUpd")]
        public HttpResponseMessage TreeNodeUpd(TreeNode Item)
        {
            try
            {
                Int32 result;
                TreeNode_BLL treenode_bll = new TreeNode_BLL();
                result = treenode_bll.TreeNodeUpd(Item);
                treenode_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TreeNode.TreeNodeUpd: " + e.Message, "TreeNodeUpd", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TreeNode.TreeNodeUpd: " + e.Message, "TreeNodeUpd", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TreeNodeDel/{TreeNodeID}")]
        public HttpResponseMessage TreeNodeDel(int TreeNodeID)
        {
            try
            {
                Int32 result;
                TreeNode_BLL treenode_bll = new TreeNode_BLL();
                result = treenode_bll.TreeNodeDel(TreeNodeID);
                treenode_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TreeNode.TreeNodeDel: " + e.Message, "TreeNodeDel", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TreeNode.TreeNodeDel: " + e.Message, "TreeNodeDel", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TreeNodeChkAdd/{TreeNodeDeviceTypeID}/{TreeNodeParentDeviceTypeID}")]
        public HttpResponseMessage TreeNodeChkAdd(int TreeNodeDeviceTypeID, int TreeNodeParentDeviceTypeID)
        {
            try
            {
                Int32 result;
                TreeNode_BLL treenode_bll = new TreeNode_BLL();
                result = treenode_bll.TreeNodeChkAdd(TreeNodeDeviceTypeID, TreeNodeParentDeviceTypeID);
                treenode_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TreeNode.TreeNodeChkAdd: " + e.Message, "TreeNodeChkAdd", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TreeNode.TreeNodeChkAdd: " + e.Message, "TreeNodeChkAdd", "TreeNode", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}