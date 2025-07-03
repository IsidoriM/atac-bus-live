namespace Landscape.DB.DML
{
    public class AdRole
    {
        #region attributes
        int? _AdRoleID;
        int? _RoleID;
        string _RoleName;
        string _AdRoleName;
        string _AdRoleDescr;
        #endregion
        #region properties
        public int? AdRoleID
        {
            get { return _AdRoleID; }
            set { _AdRoleID = value; }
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
        public string AdRoleName
        {
            get { return _AdRoleName; }
            set { _AdRoleName = value; }
        }
        public string AdRoleDescr
        {
            get { return _AdRoleDescr; }
            set { _AdRoleDescr = value; }
        }
        #endregion
    }
}
