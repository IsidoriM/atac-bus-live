using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AuthGrantRoleUpdt
    {
        #region attributes
        int? _AuthGrantRoleID;
        int? _RoleID;
        string _RoleName;
        List<int> _AuthTagIDs;
        #endregion

        #region properties
        public int? AuthGrantRoleID
        {
            get { return _AuthGrantRoleID; }
            set { _AuthGrantRoleID = value; }
        }
        public List<int> AuthTagIDs
        {
            get { return _AuthTagIDs; }
            set { _AuthTagIDs = value; }
        }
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
        #endregion

        #region constructor
        public AuthGrantRoleUpdt()
        {
            _AuthGrantRoleID = null;
            _RoleID = null;
            _RoleName = string.Empty;
            _AuthTagIDs = new List<int>();
        }
        #endregion
    }
}
