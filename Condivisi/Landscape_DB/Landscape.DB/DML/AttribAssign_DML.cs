using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AttribAssign
    {
        #region attributes
        int?    _AttribAssignID;
        int     _AttribAssignAttribID;
        int     _AttribAssignDeviceModelID;
        int     _AttribAssignDeviceTypeID;
        bool    _AttribAssignValueMandatory;
        bool    _AttribAssignValueNullable;
        bool    _AttribAssignToolTip;
        byte    _AttribAssignToolTipOrder;
        String  _AttribName;
        String  _DeviceModelName;
        String  _DeviceTypeName;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? AttribAssignID
        {
            get { return _AttribAssignID; }
            set { _AttribAssignID = value; }
        }
        public int AttribAssignAttribID
        {
            get { return _AttribAssignAttribID; }
            set { _AttribAssignAttribID = value; }
        }
        public int AttribAssignDeviceModelID
        {
            get { return _AttribAssignDeviceModelID; }
            set { _AttribAssignDeviceModelID = value; }
        }
        public int AttribAssignDeviceTypeID
        {
            get { return _AttribAssignDeviceTypeID; }
            set { _AttribAssignDeviceTypeID = value; }
        }
        public bool AttribAssignValueMandatory
        {
            get { return _AttribAssignValueMandatory; }
            set { _AttribAssignValueMandatory = value; }
        }
        public bool AttribAssignValueNullable
        {
            get { return _AttribAssignValueNullable; }
            set { _AttribAssignValueNullable = value; }
        }
        public bool AttribAssignToolTip
        {
            get { return _AttribAssignToolTip; }
            set { _AttribAssignToolTip = value; }
        }
        public byte AttribAssignToolTipOrder
        {
            get { return _AttribAssignToolTipOrder; }
            set { _AttribAssignToolTipOrder = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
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
        #endregion
    }
}
