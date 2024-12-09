namespace Landscape.DB.DML
{
    public class AcsGroupFreeAccess
    {
        #region attributes
        int _AcsGroupFreeAccessID;
        int _AcsGateGroupID;
        string _AcsGateGroupName;
        int _AcsTimeID;
        string _AcsTimeName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsGroupFreeAccessID
        {
            get { return _AcsGroupFreeAccessID; }
            set { _AcsGroupFreeAccessID = value; }
        }
        public int AcsGateGroupID
        {
            get { return _AcsGateGroupID; }
            set { _AcsGateGroupID = value; }
        }
        public string AcsGateGroupName
        {
            get { return _AcsGateGroupName; }
            set { _AcsGateGroupName = value; }
        }
        public int AcsTimeID
        {
            get { return _AcsTimeID; }
            set { _AcsTimeID = value; }
        }
        public string AcsTimeName
        {
            get { return _AcsTimeName; }
            set { _AcsTimeName = value; }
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
