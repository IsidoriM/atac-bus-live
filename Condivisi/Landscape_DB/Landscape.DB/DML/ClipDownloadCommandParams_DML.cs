using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class ClipDownloadCommandParams
    {
        #region attributes
        DateTime    _StartDate;
        int         _DurationSec;
        String      _FileName;
        String      _DownloadFileName;
        String      _ClientID;
        String      _ReturnError;
        #endregion

        #region properties
        public ClipDownloadCommandParams()
        {
        
        }
        public DateTime StartDate
        {
            get { return _StartDate; }
            set { _StartDate = value; }
        }
        public int DurationSec
        {
            get { return _DurationSec; }
            set { _DurationSec = value; }
        }
        public String FileName
        {
            get { return _FileName; }
            set { _FileName = value; }
        }
        public String DownloadFileName
        {
            get { return _DownloadFileName; }
            set { _DownloadFileName = value; }
        }
        public String ClientID
        {
            get { return _ClientID; }
            set { _ClientID = value; }
        }
        public String ReturnError
        {
            get { return _ReturnError; }
            set { _ReturnError = value; }
        }
        #endregion
    }
}
