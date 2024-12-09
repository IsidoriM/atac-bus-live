using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusAttrib
    {
        #region attributes
        int         _DeviceID;
        String      _DeviceName;
        int         _AttribID;
        String      _AttribName;//+
        String      _DisplayValue; //+
        int         _DeviceTypeID;
        String      _DeviceTypeName;
        int         _DeviceModelID;
        int         _TagID;
        String      _TagName;
        int         _ValueTypeID;
        int         _MultiAttribID;
        int         _MultiAttribStateID;//+
        String      _MultiAttribStateName;//+
        int         _StatusValueInteger;//
        Decimal     _StatusValueDecimal;//
        String      _StatusValueVarchar;//
        DateTime?   _StatusValueDateTime;//
        String      _ValueTypeRegEx;
        int         _ToolTipOrder;
        int         _DeviceParentID;
        bool        _ToolTip;
        int         _ValueTypeDataTypeID;
        #endregion

        #region properties
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public String DisplayValue
        {
            get { return _DisplayValue; }
            set { _DisplayValue = value; }
        }
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public int DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public int TagID
        {
            get { return _TagID; }
            set { _TagID = value; }
        }
        public String TagName
        {
            get { return _TagName; }
            set { _TagName = value; }
        }
        public int ValueTypeID
        {
            get { return _ValueTypeID; }
            set { _ValueTypeID = value; }
        }
        public int MultiAttribID
        {
            get { return _MultiAttribID; }
            set { _MultiAttribID = value; }
        }
        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public int StatusValueInteger
        {
            get { return _StatusValueInteger; }
            set { _StatusValueInteger = value; }
        }
        public Decimal StatusValueDecimal
        {
            get { return _StatusValueDecimal; }
            set { _StatusValueDecimal = value; }
        }
        public String StatusValueVarchar
        {
            get { return _StatusValueVarchar; }
            set { _StatusValueVarchar = value; }
        }
        public DateTime? StatusValueDateTime
        {
            get { return _StatusValueDateTime; }
            set { _StatusValueDateTime = value; }
        }
        public String ValueTypeRegEx
        {
            get { return _ValueTypeRegEx; }
            set { _ValueTypeRegEx = value; }
        }
        public int ToolTipOrder
        {
            get { return _ToolTipOrder; }
            set { _ToolTipOrder = value; }
        }
        public int DeviceParentID
        {
            get { return _DeviceParentID; }
            set { _DeviceParentID = value; }
        }
        public bool ToolTip
        {
            get { return _ToolTip; }
            set { _ToolTip = value; }
        }
        public int ValueTypeDataTypeID
        {
            get { return _ValueTypeDataTypeID; }
            set { _ValueTypeDataTypeID = value; }
        }
        #endregion
    }
}
