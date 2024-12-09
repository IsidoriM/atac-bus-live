using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class CamAlive
    {
        #region attributes
        int         _CamDeviceID;
        int         _ViewID;
        String      _ClientID;
        bool        _Playback;
        #endregion

        #region properties
        public int CamDeviceID
        {
            get { return _CamDeviceID; }
            set { _CamDeviceID = value; }
        }
        public int ViewID
        {
            get { return _ViewID; }
            set { _ViewID = value; }
        }
        public String ClientID
        {
            get { return _ClientID; }
            set { _ClientID = value; }
        }
        public bool Playback
        {
            get { return _Playback; }
            set { _Playback = value; }
        }
        #endregion
    }
}
