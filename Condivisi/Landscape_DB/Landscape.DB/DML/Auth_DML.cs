using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Auth
    {
        #region attributes
        int?    _AuthID;
        int     _AuthRoleID;
        int     _AuthGrantID;
        #endregion

        #region properties
        public int? AuthID
        {
            get { return _AuthID; }
            set { _AuthID = value; }
        }
        public int AuthRoleID
        {
            get { return _AuthRoleID; }
            set { _AuthRoleID = value; }
        }
        public int AuthGrantID
        {
            get { return _AuthGrantID; }
            set { _AuthGrantID = value; }
        }
        #endregion
    }
}
