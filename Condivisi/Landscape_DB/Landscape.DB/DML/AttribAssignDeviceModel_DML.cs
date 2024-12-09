using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AttribAssignDeviceModel
    {
        #region attributes
        int?    _AttribID;
        String  _AttribName;
        String  _AttribDescr;
        int     _DeviceModelID;
        int     _DeviceTypeID;
        int     _AttribValueTypeID;
        int     _AttribMultiAttribID;
        int     _AttribValueTextMaxLength;
        bool    _AttribFromPML;
        bool    _AttribValueStat;

        int?    _AttribAssignID;
        int     _AttribAssignAttribID;
        int     _AttribAssignDeviceModelID;
        int     _AttribAssignDeviceTypeID;
        bool    _AttribAssignValueMandatory;
        bool    _AttribAssignValueNullable;
        bool    _AttribAssignToolTip;
        byte    _AttribAssignToolTipOrder;

        String  _ValueTypeName;
        String  _ValueTypeFormat;
        String  _ValueTypeSymbol;
        int     _ValueTypeDataTypeID;
        String  _ValueTypeRegEx;
        String  _ValueTypeTrue;
        String  _ValueTypeFalse;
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
        public int DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public int AttribValueTypeID
        {
            get { return _AttribValueTypeID; }
            set { _AttribValueTypeID = value; }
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
        public bool AttribValueStat
        {
            get { return _AttribValueStat; }
            set { _AttribValueStat = value; }
        }
        public int? AttribAssignID
        {
            get { return _AttribAssignID; }
            set { _AttribAssignID = value; }
        }
        public int AttribAssignAttribID
        {
            get { return _AttribAssignAttribID; }
            set { _AttribAssignAttribID = value; }
        }
        public int AttribAssignDeviceModelID
        {
            get { return _AttribAssignDeviceModelID; }
            set { _AttribAssignDeviceModelID = value; }
        }
        public int AttribAssignDeviceTypeID
        {
            get { return _AttribAssignDeviceTypeID; }
            set { _AttribAssignDeviceTypeID = value; }
        }
        public bool AttribAssignValueMandatory
        {
            get { return _AttribAssignValueMandatory; }
            set { _AttribAssignValueMandatory = value; }
        }
        public bool AttribAssignValueNullable
        {
            get { return _AttribAssignValueNullable; }
            set { _AttribAssignValueNullable = value; }
        }
        public bool AttribAssignToolTip
        {
            get { return _AttribAssignToolTip; }
            set { _AttribAssignToolTip = value; }
        }
        public byte AttribAssignToolTipOrder
        {
            get { return _AttribAssignToolTipOrder; }
            set { _AttribAssignToolTipOrder = value; }
        }
        public String ValueTypeName
        {
            get { return _ValueTypeName; }
            set { _ValueTypeName = value; }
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
        #endregion
    }
}
