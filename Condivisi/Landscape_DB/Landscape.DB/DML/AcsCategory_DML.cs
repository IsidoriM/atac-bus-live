using System;
using System.ComponentModel.DataAnnotations;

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
        AcsTimeCategoryGroup[] _Times;
        int[] _Groups;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Categoria ID")]
        public int AcsCategoryID
        {
            get { return _AcsCategoryID; }
            set { _AcsCategoryID = value; }
        }

        [JsonAlias("Categoria Nome")]
        public string AcsCategoryName
        {
            get { return _AcsCategoryName; }
            set { _AcsCategoryName = value; }
        }

        [JsonAlias("Categoria data inizio")]
        public string AcsCategoryDateStart
        {
            get { return _AcsCategoryDateStart; }
            set { _AcsCategoryDateStart = value; }
        }

        [JsonAlias("Categoria data fine")]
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
        public AcsTimeCategoryGroup[] Times
        {
            get { return _Times; }
            set { _Times = value; }
        }
        public int[] Groups
        {
            get { return _Groups; }
            set { _Groups = value; }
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
