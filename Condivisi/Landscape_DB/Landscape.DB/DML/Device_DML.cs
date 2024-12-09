using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Device
    {
        #region attributes
        int?    _DeviceID;
        String  _DeviceName;
        String  _DeviceDescr;
        String  _DeviceSerialNumb;
        String  _DeviceModelName;
        String  _DeviceBrandName;
        int     _DeviceTenantID;
        string  _TenantName;
        int     _DeviceClassID;
        int?    _DeviceParentID;
        int?    _Device2ParentID;
        int     _DeviceDeviceModelID;
        int     _DeviceLocationID;
        int     _DeviceSubLocationID;
        String  _LocationName;
        int     _DeviceSiteID;
        String  _SiteName;
        int     _DevicePmlDeviceID;
        int     _DeviceTagID;
        int     _DevicePlanPosX;
        int     _DevicePlanPosY;
        int     _DeviceSubPlanPosX;
        int     _DeviceSubPlanPosY;
        String  _DeviceTypeName;
        int     _DeviceTypeImgIconID;
        int     _DeviceModelImgIconID;
        int     _DeviceModelDeviceTypeID;
        bool    _DeviceShowPlan;
        bool    _DeviceShowTree;
        bool    _DeviceSkipParentAttribs;
        //int     _IconID;
        int     _IconImgId;
        int     _TotalPages;
        int     _TotalCount;
        int     _NodeLevel;
        String  _NodePath;
        #endregion

        #region properties
        public int? DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String DeviceDescr
        {
            get { return _DeviceDescr; }
            set { _DeviceDescr = value; }
        }
        public String DeviceSerialNumb
        {
            get { return _DeviceSerialNumb; }
            set { _DeviceSerialNumb = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public String DeviceBrandName
        {
            get { return _DeviceBrandName; }
            set { _DeviceBrandName = value; }
        }
        public int DeviceTenantID
        {
            get { return _DeviceTenantID; }
            set { _DeviceTenantID = value; }
        }
        public String TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
        }
        public int DeviceClassID
        {
            get { return _DeviceClassID; }
            set { _DeviceClassID = value; }
        }
        public int? DeviceParentID
        {
            get { return _DeviceParentID; }
            set { _DeviceParentID = value; }
        }
        public int? Device2ParentID
        {
            get { return _Device2ParentID; }
            set { _Device2ParentID = value; }
        }
        public int DeviceDeviceModelID
        {
            get { return _DeviceDeviceModelID; }
            set { _DeviceDeviceModelID = value; }
        }
        public int DeviceLocationID
        {
            get { return _DeviceLocationID; }
            set { _DeviceLocationID = value; }
        }
        public int DeviceSubLocationID
        {
            get { return _DeviceSubLocationID; }
            set { _DeviceSubLocationID = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public int DeviceSiteID
        {
            get { return _DeviceSiteID; }
            set { _DeviceSiteID = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public int DevicePmlDeviceID
        {
            get { return _DevicePmlDeviceID; }
            set { _DevicePmlDeviceID = value; }
        }
        public int DeviceTagID
        {
            get { return _DeviceTagID; }
            set { _DeviceTagID = value; }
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
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public int DeviceTypeImgIconID
        {
            get { return _DeviceTypeImgIconID; }
            set { _DeviceTypeImgIconID = value; }
        }
        public int DeviceModelImgIconID
        {
            get { return _DeviceModelImgIconID; }
            set { _DeviceModelImgIconID = value; }
        }
        public int DeviceModelDeviceTypeID
        {
            get { return _DeviceModelDeviceTypeID; }
            set { _DeviceModelDeviceTypeID = value; }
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
        public bool DeviceSkipParentAttribs
        {
            get { return _DeviceSkipParentAttribs; }
            set { _DeviceSkipParentAttribs = value; }
        }
        public int IconImgId
        {
            get { return _IconImgId; }
            set { _IconImgId = value; }
        }
        public int NodeLevel
        {
            get { return _NodeLevel; }
            set { _NodeLevel = value; }
        }
        public String NodePath
        {
            get { return _NodePath; }
            set { _NodePath = value; }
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
