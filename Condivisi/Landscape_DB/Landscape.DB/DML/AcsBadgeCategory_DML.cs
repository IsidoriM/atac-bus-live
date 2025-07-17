using System;
using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class AcsBadgeCategory
    {
        #region attributes
        int _AcsBadgeCategoryID;
        int _AcsBadgeID;
        string _AcsBadgeCode;
        string _AcsBadgeSN;
        string _AcsCategoryName;
        int _AcsCategoryID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Relazione ID")]
        public int AcsBadgeCategoryID
        {
            get { return _AcsBadgeCategoryID; }
            set { _AcsBadgeCategoryID = value; }
        }
        [JsonAlias("Chiave ID")]
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }
        [JsonAlias("Chiave marking")]
        public string AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }
        [JsonAlias("Chiave etichetta")]
        public string AcsBadgeSN
        {
            get { return _AcsBadgeSN; }
            set { _AcsBadgeSN = value; }
        }
        [JsonAlias("Categoria ID")]
        public int AcsCategoryID
        {
            get { return _AcsCategoryID; }
            set { _AcsCategoryID = value; }
        }
        [JsonAlias("Categoria nome")]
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
