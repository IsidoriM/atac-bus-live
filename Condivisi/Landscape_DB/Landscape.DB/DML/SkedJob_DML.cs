using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class SkedJob
    {
        #region attributes
        int         _SkedID;
        DateTime    _SkedDate;
        int         _SkedJobID;
        int         _SkedJobSiteID;
        bool        _SkedExecuted;
        String      _SkedJobName;
        String      _SkedJobDescr;
        int         _TotalPages;
        int         _TotalCount;
        #endregion

        #region properties
        public int SkedID
        {
            get { return _SkedID; }
            set { _SkedID = value; }
        }
        public DateTime SkedDate
        {
            get { return _SkedDate; }
            set { _SkedDate = value; }
        }
        public int SkedJobID
        {
            get { return _SkedJobID; }
            set { _SkedJobID = value; }
        }
        public bool SkedExecuted
        {
            get { return _SkedExecuted; }
            set { _SkedExecuted = value; }
        }
        public int SkedJobSiteID
        {
            get { return _SkedJobSiteID; }
            set { _SkedJobSiteID = value; }
        }
        public String SkedJobName
        {
            get { return _SkedJobName; }
            set { _SkedJobName = value; }
        }
        public String SkedJobDescr
        {
            get { return _SkedJobDescr; }
            set { _SkedJobDescr = value; }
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
