using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class SkedCloneDay
    {
        #region attributes
        DateTime    _SkedDate;
        DateTime    _SkedStartDate;
        DateTime    _SkedEndDate;
        #endregion

        #region properties
        public DateTime SkedDate
        {
            get { return _SkedDate; }
            set { _SkedDate = value; }
        }
        public DateTime SkedStartDate
        {
            get { return _SkedStartDate; }
            set { _SkedStartDate = value; }
        }
        public DateTime SkedEndDate
        {
            get { return _SkedEndDate; }
            set { _SkedEndDate = value; }
        }
        #endregion
    }
}
