using System;

namespace Landscape.DB.DML
{
    public class AuthTag
    {
        #region attributes
        int? _AuthTagID;
        String _AuthTagName;
        #endregion

        #region properties
        public int? AuthTagID
        {
            get { return _AuthTagID; }
            set { _AuthTagID = value; }
        }
        public String AuthTagName
        {
            get { return _AuthTagName; }
            set { _AuthTagName = value; }
        }
        #endregion
    }
}
