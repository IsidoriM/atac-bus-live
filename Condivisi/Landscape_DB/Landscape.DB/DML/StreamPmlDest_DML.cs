using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StreamPmlDest
    {
        #region attributes
        int         _DeviceID;
        String      _DeviceName;
        String      _UdpIP;
        int         _UdpPort;
        bool        _Active;
        String      _ClientID;
        bool        _Playback;
        int         _DeviceCamStreamID;
        #endregion

        #region properties
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String UdpIP
        {
            get { return _UdpIP; }
            set { _UdpIP = value; }
        }
        public int UdpPort
        {
            get { return _UdpPort; }
            set { _UdpPort = value; }
        }
        public bool Active
        {
            get { return _Active; }
            set { _Active = value; }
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
        public int DeviceCamStreamID
        {
            get { return _DeviceCamStreamID; }
            set { _DeviceCamStreamID = value; }
        }
        #endregion
    }
}
