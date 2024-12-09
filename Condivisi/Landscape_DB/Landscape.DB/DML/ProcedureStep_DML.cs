using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class ProcedureStep
    {
        #region attributes
        int     _ProcedureStepID;
        String  _ProcedureStepDescr;
        int     _ProcedureStepProcedureID;
        int     _ProcedureStepRoleID;
        int     _ProcedureStepOrder;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int ProcedureStepID
        {
            get { return _ProcedureStepID; }
            set { _ProcedureStepID = value; }
        }
        public String ProcedureStepDescr
        {
            get { return _ProcedureStepDescr; }
            set { _ProcedureStepDescr = value; }
        }
        public int ProcedureStepProcedureID
        {
            get { return _ProcedureStepProcedureID; }
            set { _ProcedureStepProcedureID = value; }
        }
        public int ProcedureStepRoleID
        {
            get { return _ProcedureStepRoleID; }
            set { _ProcedureStepRoleID = value; }
        }
        public int ProcedureStepOrder
        {
            get { return _ProcedureStepOrder; }
            set { _ProcedureStepOrder = value; }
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
