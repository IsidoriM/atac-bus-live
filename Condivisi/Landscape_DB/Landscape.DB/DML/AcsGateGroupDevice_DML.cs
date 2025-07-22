using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class AcsGateGroupDevice
    {
        #region attributes
        int _AcsGateGroupDeviceID;
        int _DeviceID;
        string _DeviceName;
        int _AcsGateGroupID;
        string _AcsGateGroupName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Relazione ID")]
        public int AcsGateGroupDeviceID
        {
            get { return _AcsGateGroupDeviceID; }
            set { _AcsGateGroupDeviceID = value; }
        }
        [JsonAlias("Dispositivo ID")]
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        [JsonAlias("Dispositivo nome")]
        public string DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        [JsonAlias("Gruppo ID")]
        public int AcsGateGroupID
        {
            get { return _AcsGateGroupID; }
            set { _AcsGateGroupID = value; }
        }
        [JsonAlias("Gruppo nome")]
        public string AcsGateGroupName
        {
            get { return _AcsGateGroupName; }
            set { _AcsGateGroupName = value; }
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
