using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class CamRec
    {
        #region attributes
        int     _CamRecDeviceID;
        int     _CamRecCamDeviceID;
        #endregion

        #region properties
        public int CamRecDeviceID
        {
            get { return _CamRecDeviceID; }
            set { _CamRecDeviceID = value; }
        }
        public int CamRecCamDeviceID
        {
            get { return _CamRecCamDeviceID; }
            set { _CamRecCamDeviceID = value; }
        }
        #endregion
    }
}
