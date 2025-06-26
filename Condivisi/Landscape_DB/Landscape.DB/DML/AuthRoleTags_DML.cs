using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AuthRoleTags
    {
        #region attributes
        int? _RoleID;
        string _RoleName;
        Dictionary<int, string> _Tags = new Dictionary<int, string>();
        public int TotalCount { get; set; } = 0;
        public int TotalPages { get; set; } = 0;
        #endregion

        #region properties

        public int? RoleID
        {
            get { return _RoleID; }
            set { _RoleID = value; }
        }

        public string RoleName
        {
            get { return _RoleName; }
            set { _RoleName = value; }
        }

        public Dictionary<int, string> Tags
        {
            get { return _Tags; }
            set { _Tags = value; }
        }
        #endregion
    }
}