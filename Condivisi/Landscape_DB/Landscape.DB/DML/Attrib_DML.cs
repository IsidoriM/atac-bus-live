using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Attrib
    {
        #region attributes
        int?     _AttribID;
        String  _AttribName;
        String  _AttribDescr;
        int     _AttribValueTypeID;
        String  _ValueTypeName;
        int     _AttribMultiAttribID;
        int     _AttribValueTextMaxLength;
        bool    _AttribFromPML;
        int     _DataType;
        bool    _AttribValueStat;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public String AttribDescr
        {
            get { return _AttribDescr; }
            set { _AttribDescr = value; }
        }
        public int AttribValueTypeID
        {
            get { return _AttribValueTypeID; }
            set { _AttribValueTypeID = value; }
        }
        public String ValueTypeName
        {
            get { return _ValueTypeName; }
            set { _ValueTypeName = value; }
        }
        public int AttribMultiAttribID
        {
            get { return _AttribMultiAttribID; }
            set { _AttribMultiAttribID = value; }
        }
        public int AttribValueTextMaxLength
        {
            get { return _AttribValueTextMaxLength; }
            set { _AttribValueTextMaxLength = value; }
        }
        public bool AttribFromPML
        {
            get { return _AttribFromPML; }
            set { _AttribFromPML = value; }
        }
        public int DataTypeID
        {
            get { return _DataType; }
            set { _DataType = value; }
        }
        public bool AttribValueStat
        {
            get { return _AttribValueStat; }
            set { _AttribValueStat = value; }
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
