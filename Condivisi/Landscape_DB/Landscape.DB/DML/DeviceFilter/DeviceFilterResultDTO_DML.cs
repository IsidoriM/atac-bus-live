using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.DeviceFilter
{
    public class DeviceFilterResultDTO
    {
        public int DeviceID { get; set; }  // ----------------------
        public string DeviceName { get; set; }   // ----------------------
        public string DeviceDescr { get; set; }  // ----------------------
        public string DeviceSerialNumb { get; set; }  // ----------------------
        public int? DeviceDeviceModelID { get; set; }  // ----------------------
        public int? DeviceLocationID { get; set; }  // ----------------------
        public string DeviceLocationName { get; set; }  // ----------------------
        public bool DeviceOnMaintenance { get; set; }  // ----------------------
        public int DeviceTenantID { get; set; }  // ----------------------
        public string DeviceModelName { get; set; }  // ----------------------
        public string DeviceTypeName { get; set; }  // ----------------------
        public string TenantName { get; set; }  // ----------------------
        public string DeviceBrandName { get; set; }// ---------------------- 
        public int DeviceClassID { get; set; }   // ----------------------  
        public int? DeviceParentID { get; set; }  // ----------------------
        public int? Device2ParentID { get; set; }  // ----------------------
        public int DeviceSubLocationID { get; set; }  // ----------------------
        public int DeviceSiteID { get; set; }   
        public string SiteName { get; set; }   
        public string CityName { get; set; }  // ----------------------
        public string ProvinceName { get; set; }  // ----------------------
        public string RegionName { get; set; }  // ----------------------
        public int CityID { get; set; }  // ----------------------
        public int ProvinceID { get; set; }  // ----------------------
        public int RegionID { get; set; }  // ----------------------
        public int DevicePmlDeviceID { get; set; }  // ----------------------
        public int DeviceTagID { get; set; }  // ----------------------
        public int DevicePlanPosX { get; set; }  // ----------------------
        public int DevicePlanPosY { get; set; }  // ----------------------
        public int DeviceSubPlanPosX { get; set; }  // ----------------------
        public int DeviceSubPlanPosY { get; set; }  // ----------------------
        public int DeviceTypeImgIconID { get; set; }// ----------------------
        public int DeviceModelImgIconID { get; set; }// ----------------------
        public int DeviceModelDeviceTypeID { get; set; }   
        public bool DeviceShowPlan { get; set; }  // ----------------------
        public bool DeviceShowTree { get; set; }  // ----------------------
        public bool DeviceSkipParentAttribs { get; set; }  // ----------------------
        public int IconImgId { get; set; }// ---------------------- 
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public int RowNum { get; set; }    // ----------------------
    }
}
