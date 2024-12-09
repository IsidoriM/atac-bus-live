namespace Landscape.DB.DML
{
    public class AcsBadgeType
    {
        #region attributes
        int _AcsBadgeTypeID;
        string _AcsBadgeTypeName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsBadgeTypeID
        {
            get { return _AcsBadgeTypeID; }
            set { _AcsBadgeTypeID = value; }
        }
        public string AcsBadgeTypeName
        {
            get { return _AcsBadgeTypeName; }
            set { _AcsBadgeTypeName = value; }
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