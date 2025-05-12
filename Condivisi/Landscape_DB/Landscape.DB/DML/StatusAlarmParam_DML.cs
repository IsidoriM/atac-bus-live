using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusAlarmParam
    {
        #region attributes
        int     _DeviceID;
        bool    _GetChildren;
        bool    _FromPMLOnly;
        bool    _HideArea;
        int     _MaxPriorityID;
        int     _PriorityID;
        int?    _MaxAlarmStateID;
        int     _DeviceClassID;
        int     _DeviceTypeID;
        int     _DeviceModelID;
        int     _MultiAttribStateID;
        int     _AttribID;
        int     _SiteID;
        int     _LocationID;
        int     _PlanID;
        int[]   _Tenants;
        int     _UserID;
        int     _TenantID;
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
        public bool FromPMLOnly
        {
            get { return _FromPMLOnly; }
            set { _FromPMLOnly = value; }
        }
        public bool HideArea
        {
            get { return _HideArea; }
            set { _HideArea = value; }
        }
        public int MaxPriorityID
        {
            get { return _MaxPriorityID; }
            set { _MaxPriorityID = value; }
        }
        public int PriorityID
        {
            get { return _PriorityID; }
            set { _PriorityID = value; }
        }
        public int? MaxAlarmStateID
        {
            get { return _MaxAlarmStateID; }
            set { _MaxAlarmStateID = value; }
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
        public int DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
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
        public int PlanID
        {
            get { return _PlanID; }
            set { _PlanID = value; }
        }
        public int[] Tenants
        {
            get { return _Tenants; }
            set { _Tenants = value; }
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
