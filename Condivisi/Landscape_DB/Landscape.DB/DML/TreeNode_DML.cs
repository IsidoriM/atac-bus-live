using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class TreeNode
    {
        #region attributes
        int?    _TreeNodeID;
        int     _TreeNodeDeviceTypeID;
        int     _TreeNodeParentDeviceTypeID;
        int     _TotalPages;
        int     _TotalCount;
        String  _DeviceTypeName;
        String  _ChildDeviceTypeName;
        #endregion

        #region properties
        public int? TreeNodeID
        {
            get { return _TreeNodeID; }
            set { _TreeNodeID = value; }
        }
        public int TreeNodeDeviceTypeID
        {
            get { return _TreeNodeDeviceTypeID; }
            set { _TreeNodeDeviceTypeID = value; }
        }
        public int TreeNodeParentDeviceTypeID
        {
            get { return _TreeNodeParentDeviceTypeID; }
            set { _TreeNodeParentDeviceTypeID = value; }
        }
        public int TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }
        public int TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String ChildDeviceTypeName
        {
            get { return _ChildDeviceTypeName; }
            set { _ChildDeviceTypeName = value; }
        }
        #endregion
    }
}
