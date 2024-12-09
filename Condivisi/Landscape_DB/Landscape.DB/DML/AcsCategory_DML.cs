using System;

namespace Landscape.DB.DML
{
    public class AcsCategory
    {
        #region attributes
        int _AcsCategoryID;
        string  _AcsCategoryName;
        string  _AcsCategoryDateStart;
        string  _AcsCategoryDateEnd;
        string  _AcsCategoryColor;
        bool    _AcsCategoryFreeAccess;
        int     _TenantID;
        string  _TenantName;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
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
        public string AcsCategoryDateStart
        {
            get { return _AcsCategoryDateStart; }
            set { _AcsCategoryDateStart = value; }
        }
        public string AcsCategoryDateEnd
        {
            get { return _AcsCategoryDateEnd; }
            set { _AcsCategoryDateEnd = value; }
        }
        public string AcsCategoryColor
        {
            get { return _AcsCategoryColor; }
            set { _AcsCategoryColor = value; }
        }
        public bool AcsCategoryFreeAccess
        {
            get { return _AcsCategoryFreeAccess; }
            set { _AcsCategoryFreeAccess = value; }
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
