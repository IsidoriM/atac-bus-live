using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class ProcedureStepLog
    {
        #region attributes
        int         _ProcedureStepLogID;
        int         _ProcedureStepLogProcedureLogID;
        int         _ProcedureStepLogProcedureStepID;
        int         _ProcedureStepLogRoleID;
        int         _ProcedureStepLogUserID;
        bool        _ProcedureStepLogChecked;
        String      _ProcedureStepLogDescr;
        String      _ProcedureStepLogComment;
        DateTime    _ProcedureStepLogUpdDate;
        int         _TotalPages;
        int         _TotalCount;
        #endregion

        #region properties
        public int ProcedureStepLogID
        {
            get { return _ProcedureStepLogID; }
            set { _ProcedureStepLogID = value; }
        }
        public int ProcedureStepLogProcedureLogID
        {
            get { return _ProcedureStepLogProcedureLogID; }
            set { _ProcedureStepLogProcedureLogID = value; }
        }
        public int ProcedureStepLogRoleID
        {
            get { return _ProcedureStepLogRoleID; }
            set { _ProcedureStepLogRoleID = value; }
        }
        public int ProcedureStepLogProcedureStepID
        {
            get { return _ProcedureStepLogProcedureStepID; }
            set { _ProcedureStepLogProcedureStepID = value; }
        }
        public int ProcedureStepLogUserID
        {
            get { return _ProcedureStepLogUserID; }
            set { _ProcedureStepLogUserID = value; }
        }
        public String ProcedureStepLogDescr
        {
            get { return _ProcedureStepLogDescr; }
            set { _ProcedureStepLogDescr = value; }
        }
        public String ProcedureStepLogComment
        {
            get { return _ProcedureStepLogComment; }
            set { _ProcedureStepLogComment = value; }
        }
        public bool ProcedureStepLogChecked
        {
            get { return _ProcedureStepLogChecked; }
            set { _ProcedureStepLogChecked = value; }
        }
        public DateTime ProcedureStepLogUpdDate
        {
            get { return _ProcedureStepLogUpdDate; }
            set { _ProcedureStepLogUpdDate = value; }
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
