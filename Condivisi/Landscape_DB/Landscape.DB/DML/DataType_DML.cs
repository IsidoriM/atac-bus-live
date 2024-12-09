using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class DataType
    {
        #region attributes
        int?   _DataTypeID;
        String _DataTypeName;
        String _DataTypeDescr;
        #endregion

        #region properties
        public int? DataTypeID
        {
            get { return _DataTypeID; }
            set { _DataTypeID = value; }
        }
        public String DataTypeName
        {
            get { return _DataTypeName; }
            set { _DataTypeName = value; }
        }
        public String DataTypeDescr
        {
            get { return _DataTypeDescr; }
            set { _DataTypeDescr = value; }
        }
        #endregion
    }
}
