using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class SkedAction
    {
        #region attributes
        int         _SkedActionID;
        String      _SkedActionDescr;
        int         _SkedActionJobID;
        int         _SkedActionDeviceID;
        String      _DeviceName;
        String      _CommandTypeName;
        int         _SkedActionCommandTypeID;
        String      _SkedActionCommandParams;
        #endregion

        #region properties
        public int SkedActionID
        {
            get { return _SkedActionID; }
            set { _SkedActionID = value; }
        }
        public String SkedActionDescr
        {
            get { return _SkedActionDescr; }
            set { _SkedActionDescr = value; }
        }
        public int SkedActionJobID
        {
            get { return _SkedActionJobID; }
            set { _SkedActionJobID = value; }
        }
        public int SkedActionDeviceID
        {
            get { return _SkedActionDeviceID; }
            set { _SkedActionDeviceID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String CommandTypeName
        {
            get { return _CommandTypeName; }
            set { _CommandTypeName = value; }
        }
        public int SkedActionCommandTypeID
        {
            get { return _SkedActionCommandTypeID; }
            set { _SkedActionCommandTypeID = value; }
        }
        public String SkedActionCommandParams
        {
            get { return _SkedActionCommandParams; }
            set { _SkedActionCommandParams = value; }
        }
        #endregion
    }
}
