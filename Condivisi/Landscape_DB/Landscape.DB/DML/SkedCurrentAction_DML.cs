using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class SkedCurrentAction
    {
        #region attributes
        int     _SkedID;
        int     _SkedActionID;
        int     _SkedActionCommandTypeID;
        int     _SkedActionDeviceID;
        #endregion

        #region properties
        public int SkedID
        {
            get { return _SkedID; }
            set { _SkedID = value; }
        }
        public int SkedActionID
        {
            get { return _SkedActionID; }
            set { _SkedActionID = value; }
        }
        public int SkedActionCommandTypeID
        {
            get { return _SkedActionCommandTypeID; }
            set { _SkedActionCommandTypeID = value; }
        }
        public int SkedActionDeviceID
        {
            get { return _SkedActionDeviceID; }
            set { _SkedActionDeviceID = value; }
        }
        #endregion
    }
}
