using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Patrol
    {
        #region attributes
        int     _PatrolID;
        String  _PatrolName;
        int     _PatrolTime;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int PatrolID
        {
            get { return _PatrolID; }
            set { _PatrolID = value; }
        }
        public String PatrolName
        {
            get { return _PatrolName; }
            set { _PatrolName = value; }
        }
        public int PatrolTime
        {
            get { return _PatrolTime; }
            set { _PatrolTime = value; }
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
