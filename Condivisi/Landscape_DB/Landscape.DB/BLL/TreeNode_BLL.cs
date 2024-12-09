using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class TreeNode_BLL : BLLBase
    {
        private TreeNode_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public TreeNode_BLL()
        {
            ItemDAL = new TreeNode_DAL();
        }

        public List<TreeNode> TreeNodeGet(int TreeNodeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            TreeNode _Item = default(TreeNode);
            List<TreeNode> Lista = new List<TreeNode>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TreeNodeGet(TreeNodeID, PageNumber, PageSize, DeviceTypeName);
                while (oReader.Read())
                {
                    _Item = new TreeNode();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<Device> TreeNodeGetParent(int ChildrenDeviceModelID, int SiteID)
        {
            Device _Item = default(Device);
            List<Device> Lista = new List<Device>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TreeNodeGetParent(ChildrenDeviceModelID, SiteID);
                while (oReader.Read())
                {
                    _Item = new Device();
                    _Item = PopulateDeviceFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public int TreeNodeUpd(TreeNode Item)
        {
            return ItemDAL.TreeNodeUpd(Item);
        }

        public int TreeNodeDel(int TreeNodeID)
        {
            return ItemDAL.TreeNodeDel(TreeNodeID);
        }

        public int TreeNodeChkAdd(int TreeNodeDeviceTypeID, int TreeNodeParentDeviceTypeID)
        {
            return ItemDAL.TreeNodeChkAdd(TreeNodeDeviceTypeID, TreeNodeParentDeviceTypeID);
        }

        TreeNode PopulateFromReader(SqlDataReader dr)
        {
            TreeNode Item = new TreeNode();
            Item.TreeNodeID = Util.NullNumberToZero(dr["TreeNodeID"]);
            Item.TreeNodeDeviceTypeID = Util.NullNumberToZero(dr["TreeNodeDeviceTypeID"]);
            Item.TreeNodeParentDeviceTypeID = Util.NullNumberToZero(dr["TreeNodeParentDeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.ChildDeviceTypeName = Util.NullStringToEmpty(dr["ChildDeviceTypeName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }

        Device PopulateDeviceFromReader(SqlDataReader dr)
        {
            Device Item = new Device();
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            return Item;
        }
    }
}
