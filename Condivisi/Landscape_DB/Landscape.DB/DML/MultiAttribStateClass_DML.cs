using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class MultiAttribStateClass
    {
        #region attributes
        int? _MultiAttribStateClassID;
        String _MultiAttribStateClassName;
        String _MultiAttribStateClassDescr;
        DateTime? _MultiAttribStateClassDeleteDate;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int? MultiAttribStateClassID
        {
            get { return _MultiAttribStateClassID; }
            set { _MultiAttribStateClassID = value; }
        }
        public String MultiAttribStateClassName
        {
            get { return _MultiAttribStateClassName; }
            set { _MultiAttribStateClassName = value; }
        }
        public String MultiAttribStateClassDescr
        {
            get { return _MultiAttribStateClassDescr; }
            set { _MultiAttribStateClassDescr = value; }
        }
        public DateTime? MultiAttribStateClassDeleteDate
        {
            get { return _MultiAttribStateClassDeleteDate; }
            set { _MultiAttribStateClassDeleteDate = value; }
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
