using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class File
    {
        #region attributes
        int     _FileID;
        String  _FileName;
        String  _FileDescr;
        Byte[]  _FileData;
        int     _ProcedureStepID;
        int     _TicketID;
        #endregion

        #region properties
        public int FileID
        {
            get { return _FileID; }
            set { _FileID = value; }
        }
        public String FileName
        {
            get { return _FileName; }
            set { _FileName = value; }
        }
        public String FileDescr
        {
            get { return _FileDescr; }
            set { _FileDescr = value; }
        }
        public Byte[] FileData
        {
            get { return _FileData; }
            set { _FileData = value; }
        }
        public int ProcedureStepID
        {
            get { return _ProcedureStepID; }
            set { _ProcedureStepID = value; }
        }
        public int TicketID
        {
            get { return _TicketID; }
            set { _TicketID = value; }
        }
        #endregion
    }
}
