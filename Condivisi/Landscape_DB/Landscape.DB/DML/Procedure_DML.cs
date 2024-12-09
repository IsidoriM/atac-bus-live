using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Procedure
    {
        #region attributes
        int     _ProcedureID;
        String  _ProcedureName;
        String  _ProcedureDescr;
        String  _ObjectName;
        String  _MultiAttribStateName;
        int     _ProcedureSiteID;
        int     _ProcedureDeviceID;
        int     _ProcedureDeviceTypeID;
        int     _ProcedureDeviceModelID;
        int     _ProcedureAttribID;
        int     _ProcedureMultiAttribStateID;
        bool    _ProcedureActive;
        bool    _ProcedureMandatory;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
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
        public int ProcedureSiteID
        {
            get { return _ProcedureSiteID; }
            set { _ProcedureSiteID = value; }
        }
        public String ProcedureDescr
        {
            get { return _ProcedureDescr; }
            set { _ProcedureDescr = value; }
        }
        public String ObjectName
        {
            get { return _ObjectName; }
            set { _ObjectName = value; }
        }
        public int ProcedureDeviceID
        {
            get { return _ProcedureDeviceID; }
            set { _ProcedureDeviceID = value; }
        }
        public int ProcedureDeviceTypeID
        {
            get { return _ProcedureDeviceTypeID; }
            set { _ProcedureDeviceTypeID = value; }
        }
        public int ProcedureDeviceModelID
        {
            get { return _ProcedureDeviceModelID; }
            set { _ProcedureDeviceModelID = value; }
        }
        public int ProcedureAttribID
        {
            get { return _ProcedureAttribID; }
            set { _ProcedureAttribID = value; }
        }
        public int ProcedureMultiAttribStateID
        {
            get { return _ProcedureMultiAttribStateID; }
            set { _ProcedureMultiAttribStateID = value; }
        }
        public bool ProcedureActive
        {
            get { return _ProcedureActive; }
            set { _ProcedureActive = value; }
        }
        public bool ProcedureMandatory
        {
            get { return _ProcedureMandatory; }
            set { _ProcedureMandatory = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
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
