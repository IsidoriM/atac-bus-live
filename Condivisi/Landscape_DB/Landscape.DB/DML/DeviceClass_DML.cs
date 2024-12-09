using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class DeviceClass
    {
        #region attributes
        int?    _DeviceClassID;
        String  _DeviceClassName;
        String  _DeviceClassDescr;
        #endregion

        #region properties
        public int? DeviceClassID
        {
            get { return _DeviceClassID; }
            set { _DeviceClassID = value; }
        }
        public String DeviceClassName
        {
            get { return _DeviceClassName; }
            set { _DeviceClassName = value; }
        }
        public String DeviceClassDescr
        {
            get { return _DeviceClassDescr; }
            set { _DeviceClassDescr = value; }
        }
        #endregion
    }
}
