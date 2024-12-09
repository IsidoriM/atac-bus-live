using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class View
    {
        #region attributes
        int     _ViewID;
        String  _ViewName;
        String  _ViewDescr;
        int     _ViewViewLayoutID;
        String  _ViewLayoutName;
        byte[]  _ViewLayoutThumb;
        bool    _IsPatrol;
        int     _PatrolTime;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int ViewID
        {
            get { return _ViewID; }
            set { _ViewID = value; }
        }
        public String ViewName
        {
            get { return _ViewName; }
            set { _ViewName = value; }
        }
        public String ViewDescr
        {
            get { return _ViewDescr; }
            set { _ViewDescr = value; }
        }
        public int ViewViewLayoutID
        {
            get { return _ViewViewLayoutID; }
            set { _ViewViewLayoutID = value; }
        }
        public String ViewLayoutName
        {
            get { return _ViewLayoutName; }
            set { _ViewLayoutName = value; }
        }
        public byte[] ViewLayoutThumb
        {
            get { return _ViewLayoutThumb; }
            set { _ViewLayoutThumb = value; }
        }
        public bool IsPatrol
        {
            get { return _IsPatrol; }
            set { _IsPatrol = value; }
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
