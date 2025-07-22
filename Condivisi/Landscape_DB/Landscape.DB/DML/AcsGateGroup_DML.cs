using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class AcsGateGroup
    {
        #region attributes
        int _AcsGateGroupID;
        string _AcsGateGroupName;
        int _AcsGateGroupLocationID;
        string _AcsGateGroupLocationName;
        int _TenantID;
        string _TenantName;
        AcsGateGroupDevice[] _Devices;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("ID Zona")]
        public int AcsGateGroupID
        {
            get { return _AcsGateGroupID; }
            set { _AcsGateGroupID = value; }
        }

        [JsonAlias("Nome Zona")]
        public string AcsGateGroupName
        {
            get { return _AcsGateGroupName; }
            set { _AcsGateGroupName = value; }
        }
        public int AcsGateGroupLocationID
        {
            get { return _AcsGateGroupLocationID; }
            set { _AcsGateGroupLocationID = value; }
        }

        [JsonAlias("Nome ubicazione zona")]
        public string AcsGateGroupLocationName
        {
            get { return _AcsGateGroupLocationName; }
            set { _AcsGateGroupLocationName = value; }
        }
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
        public AcsGateGroupDevice[] Devices
        {
            get { return _Devices; }
            set { _Devices = value; }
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
