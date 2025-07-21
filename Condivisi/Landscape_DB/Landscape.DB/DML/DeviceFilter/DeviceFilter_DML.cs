using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.DeviceFilter
{
    public class DeviceFilter
    {
        public string DeviceName { get; set; }
        public string DeviceDescr { get; set; }
        public string DeviceSerialNumb { get; set; }
        public int? DeviceDeviceModelID { get; set; }
        public int? DeviceLocationID { get; set; }
        public string DeviceLocationName { get; set; }
        public string DeviceModelName { get; set; }
        public bool? DeviceOnMaintenance { get; set; }

        public int? DeviceID { get; set; }
        public string SiteName { get; set; }
        //public int? RegionID { get; set; }   
        //public int? ProvinceID { get; set; } 

        public List<int> RegionIDs { get; set; }
        public List<int> ProvinceIDs { get; set; }
        public List<int> DeviceTenantIDs { get; set; }
        public List<int> DeviceModelDeviceTypeIDs { get; set; }

        public string OrderByField { get; set; } = "DeviceName";
        public string OrderByDir { get; set; } = "ASC";

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public int _TotalPages { get; set; }
        public int _TotalCount { get; set; }

        // Costruttore
        public DeviceFilter()
        {
            DeviceTenantIDs = new List<int>();
            RegionIDs = new List<int>();
            ProvinceIDs = new List<int>();
            DeviceModelDeviceTypeIDs = new List<int>();
        }
    }
}
