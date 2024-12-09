using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusDevice
    {
        #region attributes
        int     _AreaID;
        int     _DeviceID;
        String  _ElementID;
        String  _DeviceName;
        bool    _IsArea;
        bool    _AreaIsPhysical;

        bool    _FromParent;
        bool    _FromChildren;
        int     _StatusDeviceParentID;
        int     _StatusDeviceChildID;
        String  _StatusDeviceParentName;
        String  _StatusDeviceChildName;

        String  _StatusDescr;
        bool    _AlarmArea;
        String  _DeviceSerialNumb;
        int     _DeviceTypeID;
        String  _DeviceTypeName;
        int     _IconId;
        int     _IconImgId;
        int     _StatusAttribID;
        int     _StatusMultiAttribID;
        String  _MultiAttribName;
        int     _StatusMultiAttribStateID;
        String  _MultiAttribStateName;
        int     _MultiAttribStatePriorityID;
        String  _StatePriorityName;
        String  _MarkerColor;
        String  _TextColor;
        String  _TextBgColor;
        int     _DeviceModelID;
        String  _DeviceModelName;
        int     _DeviceClassID;
        String  _DeviceClassName;
        int     _TagID;
        String  _TagName;
        int     _SiteID;
        String  _SiteName;
        int     _LocationID;
        int     _DeviceSubLocationID;
        int     _DeviceParentLocationID;
        String  _LocationName;
        int     _PlanID;
        String  _PlanName;
        String  _AreaPolygon;
        int     _DeviceParentID;
        int     _DeviceLinkID;
        String  _DevicePageUrl;
        int     _DevicePlanPosX;
        int     _DevicePlanPosY;
        int     _DeviceSubPlanPosX;
        int     _DeviceSubPlanPosY;
        bool    _DeviceShowPlan;
        bool    _DeviceShowTree;
        int     _NodeLevel;
        #endregion

        #region properties
        public int AreaID
        {
            get { return _AreaID; }
            set { _AreaID = value; }
        }
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public String ElementID
        {
            get { return _ElementID; }
            set { _ElementID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public bool IsArea
        {
            get { return _IsArea; }
            set { _IsArea = value; }
        }
        public bool AreaIsPhysical
        {
            get { return _AreaIsPhysical; }
            set { _AreaIsPhysical = value; }
        }
        public bool FromParent
        {
            get { return _FromParent; }
            set { _FromParent = value; }
        }
        public bool FromChildren
        {
            get { return _FromChildren; }
            set { _FromChildren = value; }
        }
        public int StatusDeviceParentID
        {
            get { return _StatusDeviceParentID; }
            set { _StatusDeviceParentID = value; }
        }
        public int StatusDeviceChildID
        {
            get { return _StatusDeviceChildID; }
            set { _StatusDeviceChildID = value; }
        }
        public String StatusDeviceParentName
        {
            get { return _StatusDeviceParentName; }
            set { _StatusDeviceParentName = value; }
        }
        public String StatusDeviceChildName
        {
            get { return _StatusDeviceChildName; }
            set { _StatusDeviceChildName = value; }
        }
        public String StatusDescr
        {
            get { return _StatusDescr; }
            set { _StatusDescr = value; }
        }
        public bool AlarmArea
        {
            get { return _AlarmArea; }
            set { _AlarmArea = value; }
        }
        public String DeviceSerialNumb
        {
            get { return _DeviceSerialNumb; }
            set { _DeviceSerialNumb = value; }
        }
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public int IconId
        {
            get { return _IconId; }
            set { _IconId = value; }
        }
        public int IconImgId
        {
            get { return _IconImgId; }
            set { _IconImgId = value; }
        }
        public int StatusAttribID
        {
            get { return _StatusAttribID; }
            set { _StatusAttribID = value; }
        }
        public int StatusMultiAttribID
        {
            get { return _StatusMultiAttribID; }
            set { _StatusMultiAttribID = value; }
        }
        public String MultiAttribName
        {
            get { return _MultiAttribName; }
            set { _MultiAttribName = value; }
        }
        public int StatusMultiAttribStateID
        {
            get { return _StatusMultiAttribStateID; }
            set { _StatusMultiAttribStateID = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public int MultiAttribStatePriorityID
        {
            get { return _MultiAttribStatePriorityID; }
            set { _MultiAttribStatePriorityID = value; }
        }
        public String StatePriorityName
        {
            get { return _StatePriorityName; }
            set { _StatePriorityName = value; }
        }
        public String MarkerColor
        {
            get { return _MarkerColor; }
            set { _MarkerColor = value; }
        }
        public String TextColor
        {
            get { return _TextColor; }
            set { _TextColor = value; }
        }
        public String TextBgColor
        {
            get { return _TextBgColor; }
            set { _TextBgColor = value; }
        }
        public int DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public int DeviceClassID
        {
            get { return _DeviceClassID; }
            set { _DeviceClassID = value; }
        }
        public String DeviceClassName
        {
            get { return _DeviceClassName; }
            set { _DeviceClassName = value; }
        }
        public int TagID
        {
            get { return _TagID; }
            set { _TagID = value; }
        }
        public String TagName
        {
            get { return _TagName; }
            set { _TagName = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public int DeviceSubLocationID
        {
            get { return _DeviceSubLocationID; }
            set { _DeviceSubLocationID = value; }
        }
        public int DeviceParentLocationID
        {
            get { return _DeviceParentLocationID; }
            set { _DeviceParentLocationID = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public int PlanID
        {
            get { return _PlanID; }
            set { _PlanID = value; }
        }
        public String PlanName
        {
            get { return _PlanName; }
            set { _PlanName = value; }
        }
        public String AreaPolygon
        {
            get { return _AreaPolygon; }
            set { _AreaPolygon = value; }
        }
        public int DeviceParentID
        {
            get { return _DeviceParentID; }
            set { _DeviceParentID = value; }
        }
        public int DeviceLinkID
        {
            get { return _DeviceLinkID; }
            set { _DeviceLinkID = value; }
        }
        public String DevicePageUrl
        {
            get { return _DevicePageUrl; }
            set { _DevicePageUrl = value; }
        }
        public int DevicePlanPosX
        {
            get { return _DevicePlanPosX; }
            set { _DevicePlanPosX = value; }
        }
        public int DevicePlanPosY
        {
            get { return _DevicePlanPosY; }
            set { _DevicePlanPosY = value; }
        }
        public int DeviceSubPlanPosX
        {
            get { return _DeviceSubPlanPosX; }
            set { _DeviceSubPlanPosX = value; }
        }
        public int DeviceSubPlanPosY
        {
            get { return _DeviceSubPlanPosY; }
            set { _DeviceSubPlanPosY = value; }
        }
        public bool DeviceShowPlan
        {
            get { return _DeviceShowPlan; }
            set { _DeviceShowPlan = value; }
        }
        public bool DeviceShowTree
        {
            get { return _DeviceShowTree; }
            set { _DeviceShowTree = value; }
        }
        public int NodeLevel
        {
            get { return _NodeLevel; }
            set { _NodeLevel = value; }
        }
        #endregion
    }
}
