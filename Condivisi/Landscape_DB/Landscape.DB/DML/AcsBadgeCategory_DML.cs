using System;

namespace Landscape.DB.DML
{
    public class AcsBadgeCategory
    {
        #region attributes
        int _AcsBadgeCategoryID;
        int _AcsBadgeID;
        int _AcsCategoryID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsBadgeCategoryID
        {
            get { return _AcsBadgeCategoryID; }
            set { _AcsBadgeCategoryID = value; }
        }
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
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
