namespace Landscape.DB.DML
{
    public class AcsAuthBadgeGroup
    {
        #region attributes
        int _AcsAuthBadgeGroupID;
        int _AcsBadgeID;
        int _AcsGateGroupID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsAuthBadgeGroupID
        {
            get { return _AcsAuthBadgeGroupID; }
            set { _AcsAuthBadgeGroupID = value; }
        }
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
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
