using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.DeviceFilter
{
    public class DeviceFilterResultDTO
    {
        public int DeviceID { get; set; }
        public string DeviceName { get; set; }
        public string DeviceDescr { get; set; }
        public string DeviceSerialNumb { get; set; }
        public int? DeviceDeviceModelID { get; set; }
        public int? DeviceLocationID { get; set; }
        public string DeviceLocationName { get; set; }
        public bool DeviceOnMaintenance { get; set; }
        public int DeviceTenantID { get; set; }
        public string DeviceModelName { get; set; }
        public string DeviceTypeName { get; set; }
        public string TenantName { get; set; }

        public int RowNum { get; set; }  
    }
}
