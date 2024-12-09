using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class CommandType
    {
        #region attributes
        int?    _CommandTypeID;
        String  _CommandTypeName;
        String  _CommandTypeDescr;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? CommandTypeID
        {
            get { return _CommandTypeID; }
            set { _CommandTypeID = value; }
        }
        public String CommandTypeName
        {
            get { return _CommandTypeName; }
            set { _CommandTypeName = value; }
        }
        public String CommandTypeDescr
        {
            get { return _CommandTypeDescr; }
            set { _CommandTypeDescr = value; }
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
