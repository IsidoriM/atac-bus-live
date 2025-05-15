using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Command
    {
        #region attributes
        int         _CommandID;
        int         _CommandTypeID;
        DateTime    _CommandDate;
        int?        _CommandDeviceID;
        int?        _CommandPmlDeviceID;
        string      _CommandParams;
        int         _CommandUserID;
        int         _RoleID;
        bool        _SkipInsert;
        #endregion

        #region properties
        public int CommandID
        {
            get { return _CommandID; }
            set { _CommandID = value; }
        }
        public int CommandTypeID
        {
            get { return _CommandTypeID; }
            set { _CommandTypeID = value; }
        }
        public DateTime CommandDate
        {
            get { return _CommandDate; }
            set { _CommandDate = value; }
        }
        public int? CommandPmlDeviceID
        {
            get { return _CommandPmlDeviceID; }
            set { _CommandPmlDeviceID = value; }
        }
        public int? CommandDeviceID
        {
            get { return _CommandDeviceID; }
            set { _CommandDeviceID = value; }
        }
        public string CommandParams
        {
            get { return _CommandParams; }
            set { _CommandParams = value; }
        }
        public int CommandUserID
        {
            get { return _CommandUserID; }
            set { _CommandUserID = value; }
        }
        public int RoleID
        {
            get { return _RoleID; }
            set { _RoleID = value; }
        }
        public bool Direct
        {
            get { return _SkipInsert; }
            set { _SkipInsert = value; }
        }
        #endregion
    }
}
