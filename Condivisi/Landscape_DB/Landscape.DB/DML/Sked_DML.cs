using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Sked
    {
        #region attributes
        int         _SkedID;
        int         _SkedSkedJobID;
        DateTime    _SkedDate;
        #endregion

        #region properties
        public int SkedID
        {
            get { return _SkedID; }
            set { _SkedID = value; }
        }
        public int SkedSkedJobID
        {
            get { return _SkedSkedJobID; }
            set { _SkedSkedJobID = value; }
        }
        public DateTime SkedDate
        {
            get { return _SkedDate; }
            set { _SkedDate = value; }
        }
        #endregion
    }
}
