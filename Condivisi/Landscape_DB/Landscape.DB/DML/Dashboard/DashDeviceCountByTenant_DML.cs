using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.Dashboard
{
    public class DashDeviceCountByTenant : DashboardStatsWithTenantBase
    {
        #region Attributes
        private int _DeviceID;
        private string _DeviceName;
        private string _DeviceModelName;
        private string _DeviceTypeName;
        private string _DeviceStatus;
        private int _DeviceCount;
        private int _IconID;
        private int _AcsUsersCount;

        #endregion

        #region Properties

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

        public int IconID
        {
            get { return _IconID; }
            set { _IconID = value; }
        }

        public int AcsUsersCount
        {
            get { return _AcsUsersCount; }
            set { _AcsUsersCount = value; }
        }   
   
        #endregion
    }
}
