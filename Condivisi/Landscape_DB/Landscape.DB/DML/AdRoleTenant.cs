namespace Landscape.DB.DML
{
    public class AdRoleTenant
    {
        #region attributes
        int? _AdRoleTenantID;
        int? _AdRoleID;
        int? _TenantID;
        #endregion
        #region properties
        public int? AdRoleTenantID
        {
            get { return _AdRoleTenantID; }
            set { _AdRoleTenantID = value; }
        }
        public int? AdRoleID
        {
            get { return _AdRoleID; }
            set { _AdRoleID = value; }
        }
        public int? TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        #endregion
    }
}
