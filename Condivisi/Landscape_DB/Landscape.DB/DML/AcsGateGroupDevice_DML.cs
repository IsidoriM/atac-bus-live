namespace Landscape.DB.DML
{
    public class AcsGateGroupDevice
    {
        #region attributes
        int _AcsGateGroupDeviceID;
        int _DeviceID;
        string _DeviceName;
        int _AcsGateGroupID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsGateGroupDeviceID
        {
            get { return _AcsGateGroupDeviceID; }
            set { _AcsGateGroupDeviceID = value; }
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
        public int AcsGateGroupID
        {
            get { return _AcsGateGroupID; }
            set { _AcsGateGroupID = value; }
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
