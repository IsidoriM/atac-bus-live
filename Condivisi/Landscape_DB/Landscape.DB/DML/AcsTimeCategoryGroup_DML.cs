using System.ComponentModel.DataAnnotations;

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
        [Key]
        [JsonAlias("Relazione ID")]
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
        [JsonAlias("Fascia oraria ID")]
        public int AcsTimeID
        {
            get { return _AcsTimeID; }
            set { _AcsTimeID = value; }
        }
        [JsonAlias("Fascia oraria nome")]
        public string AcsTimeName
        {
            get { return _AcsTimeName; }
            set { _AcsTimeName = value; }
        }
        [JsonAlias("Zona ID")]
        public int AcsGateGroupID
        {
            get { return _AcsGateGroupID; }
            set { _AcsGateGroupID = value; }
        }
        [JsonAlias("Zona nome")]
        public string AcsGateGroupName
        {
            get { return _AcsGateGroupName; }
            set { _AcsGateGroupName = value; }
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
