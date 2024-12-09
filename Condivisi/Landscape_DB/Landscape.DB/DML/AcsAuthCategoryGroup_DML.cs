namespace Landscape.DB.DML
{
    public class AcsAuthCategoryGroup
    {
        #region attributes
        int _AcsAuthCategoryGroupID;
        int _AcsGateGroupID;
        string _AcsGateGroupName;
        int _AcsCategoryID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsAuthCategoryGroupID
        {
            get { return _AcsAuthCategoryGroupID; }
            set { _AcsAuthCategoryGroupID = value; }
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
