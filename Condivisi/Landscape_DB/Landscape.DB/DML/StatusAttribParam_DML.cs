using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusAttribParam
    {
        #region attributes
        int         _DeviceID;
        bool        _GetChildren;
        bool        _FromPmlOnly;
        int         _DeviceClassID;
        int         _DeviceTypeID;
        int         _AttribID;
        int         _MultiAttribStateID;
        bool        _ToolTipOnly;
        int         _SiteID;
        int         _LocationID;
        int         _ExcludeDeviceType;
        int         _PlanID;
        int         _PageID;
        DateTime?   _DateMin;
        DateTime?   _DateMax;
        int         _UserID;
        int         _TenantID;
        #endregion

        #region properties
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public bool GetChildren
        {
            get { return _GetChildren; }
            set { _GetChildren = value; }
        }
        public bool FromPmlOnly
        {
            get { return _FromPmlOnly; }
            set { _FromPmlOnly = value; }
        }
        public int DeviceClassID
        {
            get { return _DeviceClassID; }
            set { _DeviceClassID = value; }
        }
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public bool ToolTipOnly
        {
            get { return _ToolTipOnly; }
            set { _ToolTipOnly = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public int ExcludeDeviceType
        {
            get { return _ExcludeDeviceType; }
            set { _ExcludeDeviceType = value; }
        }
        public int PlanID
        {
            get { return _PlanID; }
            set { _PlanID = value; }
        }
        public int PageID
        {
            get { return _PageID; }
            set { _PageID = value; }
        }
        public DateTime? DateMin
        {
            get { return _DateMin; }
            set { _DateMin = value; }
        }
        public DateTime? DateMax
        {
            get { return _DateMax; }
            set { _DateMax = value; }
        }
        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        #endregion
    }
}
