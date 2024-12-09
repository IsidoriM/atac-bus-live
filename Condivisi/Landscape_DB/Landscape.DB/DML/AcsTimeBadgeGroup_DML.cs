namespace Landscape.DB.DML
{
    public class AcsTimeBadgeGroup
    {
        #region attributes
        int _AcsTimeBadgeGroupID;
        int _AcsAuthBadgeGroupID;
        int _AcsTimeID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsTimeBadgeGroupID
        {
            get { return _AcsTimeBadgeGroupID; }
            set { _AcsTimeBadgeGroupID = value; }
        }
        public int AcsAuthBadgeGroupID
        {
            get { return _AcsAuthBadgeGroupID; }
            set { _AcsAuthBadgeGroupID = value; }
        }
        public int AcsTimeID
        {
            get { return _AcsTimeID; }
            set { _AcsTimeID = value; }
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
