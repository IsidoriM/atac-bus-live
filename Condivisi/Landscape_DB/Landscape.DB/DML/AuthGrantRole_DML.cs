namespace Landscape.DB.DML
{
    public class AuthGrantRole
    {
        #region attributes
        int? _AuthGrantRoleID;
        int? _RoleID;
        string _RoleName;
        int? _RoleOrder;
        string _AuthTagID;
        string _AuthTagName;
        int? _AuthFunctionID;
        string _AuthFunctionName;
        int? _AuthFunctionTypeID;
        string _AuthFunctionTypeName;
        int? _TotalCount;
        int? _TotalPages;
        int? _RowID;
        #endregion

        #region properties
        public int? AuthGrantRoleID
        {
            get { return _AuthGrantRoleID; }
            set { _AuthGrantRoleID = value; }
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

        public int? RoleOrder
        {
            get { return _RoleOrder; }
            set { _RoleOrder = value; }
        }

        public string AuthTagID
        {
            get { return _AuthTagID; }
            set { _AuthTagID = value; }
        }

        public string AuthTagName
        {
            get { return _AuthTagName; }
            set { _AuthTagName = value; }
        }

        public int? AuthFunctionID
        {
            get { return _AuthFunctionID; }
            set { _AuthFunctionID = value; }
        }

        public string AuthFunctionName
        {
            get { return _AuthFunctionName; }
            set { _AuthFunctionName = value; }
        }

        public int? AuthFunctionTypeID
        {
            get { return _AuthFunctionTypeID; }
            set { _AuthFunctionTypeID = value; }
        }

        public string AuthFunctionTypeName
        {
            get { return _AuthFunctionTypeName; }
            set { _AuthFunctionTypeName = value; }
        }

        public int? TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        public int? TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }

        public int? RowID
        {
            get { return _RowID; }
            set { _RowID = value; }
        }
        #endregion
    }
}