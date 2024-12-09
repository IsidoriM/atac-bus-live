using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatCountResult
    {
        public List<StatCountR> Data;
        public String LineChart;
        public int Count;
        public int RequestID;
    }
    public class StatCountR
    {
        #region attributes

        //String _DeviceName;
        //String _AttribName;
        Decimal? _Count;
        String _DisplayTime;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        //public String DeviceName
        //{
        //    get { return _DeviceName; }
        //    set { _DeviceName = value; }
        //}
        //public String AttribName
        //{
        //    get { return _AttribName; }
        //    set { _AttribName = value; }
        //}
        public Decimal? Count
        {
            get { return _Count; }
            set { _Count = value; }
        }
        public String DisplayTime
        {
            get { return _DisplayTime; }
            set { _DisplayTime = value; }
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
