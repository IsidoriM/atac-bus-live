using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatePriority
    {
        #region attributes
        int?    _StatePriorityID;
        String _StatePriorityName;
        String _StatePriorityDescr;
        #endregion

        #region properties
        public int? StatePriorityID
        {
            get { return _StatePriorityID; }
            set { _StatePriorityID = value; }
        }
        public String StatePriorityName
        {
            get { return _StatePriorityName; }
            set { _StatePriorityName = value; }
        }
        public String StatePriorityDescr
        {
            get { return _StatePriorityDescr; }
            set { _StatePriorityDescr = value; }
        }
        #endregion
    }
}
