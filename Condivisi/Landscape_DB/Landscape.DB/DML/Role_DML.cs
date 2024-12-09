using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Role
    {
        #region attributes
        int?    _RoleID;
        String _RoleName;
        String _RoleDescr;
        #endregion

        #region properties
        public int? RoleID
        {
            get { return _RoleID; }
            set { _RoleID = value; }
        }
        public String RoleName
        {
            get { return _RoleName; }
            set { _RoleName = value; }
        }
        public String RoleDescr
        {
            get { return _RoleDescr; }
            set { _RoleDescr = value; }
        }
        #endregion
    }
}
