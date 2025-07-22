using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class AcsAuthCategoryGroup
    {
        #region attributes
        int _AcsAuthCategoryGroupID;
        int _AcsGateGroupID;
        string _AcsGateGroupName;
        string _AcsCategoryName;
        int _AcsCategoryID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Relazione ID")]
        public int AcsAuthCategoryGroupID
        {
            get { return _AcsAuthCategoryGroupID; }
            set { _AcsAuthCategoryGroupID = value; }
        }
        [JsonAlias("Gruppo ID")]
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
        [JsonAlias("Zona ID")]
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
