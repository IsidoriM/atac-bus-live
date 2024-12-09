using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusAlert
    {
        #region attributes
        DateTime    _StatusUpdate;
        int         _StatusID;
        int         _DeviceID;
        String      _DeviceName;
        int         _LocationID;
        String      _LocationName;
        int         _AlertID;
        String      _AlertName;
        String      _AlertDescr;
        String      _AlertMessage;
        int         _AttribID;
        int         _AlertMultiAttribStateID;
        int         _AlertCloseMultiAttribStateID;
        int         _AlertActionID;
        String      _AlertActionText;
        int         _AlertActionCommandTypeID;
        String      _StatusDescr;
        int         _ProcedureID;
        String      _ProcedureName;
        #endregion

        #region properties
        public DateTime StatusUpdate
        {
            get { return _StatusUpdate; }
            set { _StatusUpdate = value; }
        }
        public int StatusID
        {
            get { return _StatusID; }
            set { _StatusID = value; }
        }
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
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public int AlertID
        {
            get { return _AlertID; }
            set { _AlertID = value; }
        }
        public String AlertName
        {
            get { return _AlertName; }
            set { _AlertName = value; }
        }
        public String AlertDescr
        {
            get { return _AlertDescr; }
            set { _AlertDescr = value; }
        }
        public String AlertMessage
        {
            get { return _AlertMessage; }
            set { _AlertMessage = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public int AlertMultiAttribStateID
        {
            get { return _AlertMultiAttribStateID; }
            set { _AlertMultiAttribStateID = value; }
        }
        public int AlertCloseMultiAttribStateID
        {
            get { return _AlertCloseMultiAttribStateID; }
            set { _AlertCloseMultiAttribStateID = value; }
        }
        public int AlertActionID
        {
            get { return _AlertActionID; }
            set { _AlertActionID = value; }
        }
        public String AlertActionText
        {
            get { return _AlertActionText; }
            set { _AlertActionText = value; }
        }
        public int AlertActionCommandTypeID
        {
            get { return _AlertActionCommandTypeID; }
            set { _AlertActionCommandTypeID = value; }
        }
        public String StatusDescr
        {
            get { return _StatusDescr; }
            set { _StatusDescr = value; }
        }
        public int ProcedureID
        {
            get { return _ProcedureID; }
            set { _ProcedureID = value; }
        }
        public String ProcedureName
        {
            get { return _ProcedureName; }
            set { _ProcedureName = value; }
        }
        #endregion
    }
}
