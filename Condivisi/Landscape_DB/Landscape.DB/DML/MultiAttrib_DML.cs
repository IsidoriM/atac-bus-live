using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class MultiAttrib
    {
        #region attributes
        int?    _MultiAttribID;
        String  _MultiAttribName;
        String  _MultiAttribDescr;
        int     _TotalPages;
        int     _TotalCount;
        bool    _DisableHistory;
        #endregion

        #region properties
        public int? MultiAttribID
        {
            get { return _MultiAttribID; }
            set { _MultiAttribID = value; }
        }
        public String MultiAttribName
        {
            get { return _MultiAttribName; }
            set { _MultiAttribName = value; }
        }
        public String MultiAttribDescr
        {
            get { return _MultiAttribDescr; }
            set { _MultiAttribDescr = value; }
        }
        public bool MultiAttribDisableHistory
        {
            get { return _DisableHistory; }
            set { _DisableHistory = value; }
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
