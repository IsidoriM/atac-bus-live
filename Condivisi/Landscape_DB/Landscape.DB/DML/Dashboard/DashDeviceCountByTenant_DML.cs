using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard
{
    public class DashDeviceCountByTenant
    {
        #region Attributes
        private int _TenantID;
        private string _TenantName;
        private int _DeviceID;
        private string _DeviceName;
        private string _DeviceModelName;
        private string _DeviceTypeName;
        private string _DeviceStatus;
        private int _DeviceCount;
        #endregion

        #region Properties
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }

        public string TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
        }

        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }

        public string DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }

        public string DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }

        public string DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }

        public string DeviceStatus
        {
            get { return _DeviceStatus; }
            set { _DeviceStatus = value; }
        }

        public int DeviceCount
        {
            get { return _DeviceCount; }
            set { _DeviceCount = value; }
        }
        #endregion
    }
}
