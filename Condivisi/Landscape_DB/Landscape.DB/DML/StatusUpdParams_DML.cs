using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusUpdParams
    {
        #region attributes
        int         _DeviceID;
        int         _AttribID;
        DateTime?   _StatusUpdate;
        int?        _MultiAttribStateID;
        int?        _ValueInteger;
        decimal?    _ValueDecimal;
        String      _ValueVarchar;
        DateTime?   _ValueDateTime;
        String      _StatusInfo;
        int         _UserID;
        int         _RoleID;
        int         _TenantID;
        #endregion

        #region properties
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public DateTime? StatusUpdate
        {
            get { return _StatusUpdate; }
            set { _StatusUpdate = value; }
        }
        public int? MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public int? ValueInteger
        {
            get { return _ValueInteger; }
            set { _ValueInteger = value; }
        }
        public decimal? ValueDecimal
        {
            get { return _ValueDecimal; }
            set { _ValueDecimal = value; }
        }
        public String ValueVarchar
        {
            get { return _ValueVarchar; }
            set { _ValueVarchar = value; }
        }
        public DateTime? ValueDateTime
        {
            get { return _ValueDateTime; }
            set { _ValueDateTime = value; }
        }
        public String StatusInfo
        {
            get { return _StatusInfo; }
            set { _StatusInfo = value; }
        }
        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        public int RoleID
        {
            get { return _RoleID; }
            set { _RoleID = value; }
        }
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        #endregion
    }
}
