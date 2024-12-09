using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class DeviceBrand
    {
        #region attributes
        int?    _DeviceBrandID;
        String  _DeviceBrandName;
        String  _DeviceBrandDescr;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? DeviceBrandID
        {
            get { return _DeviceBrandID; }
            set { _DeviceBrandID = value; }
        }
        public String DeviceBrandName
        {
            get { return _DeviceBrandName; }
            set { _DeviceBrandName = value; }
        }
        public String DeviceBrandDescr
        {
            get { return _DeviceBrandDescr; }
            set { _DeviceBrandDescr = value; }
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
