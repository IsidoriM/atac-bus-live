namespace Landscape.DB.DML
{
    public class AcsTimeCategoryGroup
    {
        #region attributes
        int _AcsTimeCategoryGroupID;
        int _AcsAuthCategoryGroupID;
        int _AcsTimeID;
        string _AcsTimeName;
        int _AcsGateGroupID;
        string _AcsGateGroupName;
        int _AcsCategoryID;
        string _AcsCategoryName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsTimeCategoryGroupID
        {
            get { return _AcsTimeCategoryGroupID; }
            set { _AcsTimeCategoryGroupID = value; }
        }
        public int AcsAuthCategoryGroupID
        {
            get { return _AcsAuthCategoryGroupID; }
            set { _AcsAuthCategoryGroupID = value; }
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
        public int AcsCategoryID
        {
            get { return _AcsCategoryID; }
            set { _AcsCategoryID = value; }
        }
        public string AcsCategoryName
        {
            get { return _AcsCategoryName; }
            set { _AcsCategoryName = value; }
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
