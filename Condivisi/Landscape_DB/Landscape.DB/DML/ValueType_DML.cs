using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class ValueType
    {
        #region attributes
        int?       _ValueTypeID;
        String     _ValueTypeName;
        String     _ValueTypeDescr;
        String     _ValueTypeFormat;
        String     _ValueTypeSymbol;
        int        _ValueTypeDataTypeID;
        String     _ValueTypeRegEx;
        String     _ValueTypeTrue;
        String     _ValueTypeFalse;
        int        _TotalPages;
        int        _TotalCount;
        #endregion

        #region properties
        public int? ValueTypeID
        {
            get { return _ValueTypeID; }
            set { _ValueTypeID = value; }
        }
        public String ValueTypeName
        {
            get { return _ValueTypeName; }
            set { _ValueTypeName = value; }
        }
        public String ValueTypeDescr
        {
            get { return _ValueTypeDescr; }
            set { _ValueTypeDescr = value; }
        }
        public String ValueTypeFormat
        {
            get { return _ValueTypeFormat; }
            set { _ValueTypeFormat = value; }
        }
        public String ValueTypeSymbol
        {
            get { return _ValueTypeSymbol; }
            set { _ValueTypeSymbol = value; }
        }
        public int ValueTypeDataTypeID
        {
            get { return _ValueTypeDataTypeID; }
            set { _ValueTypeDataTypeID = value; }
        }
        public String ValueTypeRegEx
        {
            get { return _ValueTypeRegEx; }
            set { _ValueTypeRegEx = value; }
        }
        public String ValueTypeTrue
        {
            get { return _ValueTypeTrue; }
            set { _ValueTypeTrue = value; }
        }
        public String ValueTypeFalse
        {
            get { return _ValueTypeFalse; }
            set { _ValueTypeFalse = value; }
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
