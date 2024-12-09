using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Grant
    {
        #region attributes
        int?    _GrantID;
        String  _GrantName;
        String  _GrantDescr;
        #endregion

        #region properties
        public int? GrantID
        {
            get { return _GrantID; }
            set { _GrantID = value; }
        }
        public String GrantName
        {
            get { return _GrantName; }
            set { _GrantName = value; }
        }
        public String GrantDescr
        {
            get { return _GrantDescr; }
            set { _GrantDescr = value; }
        }
        #endregion
    }
}
