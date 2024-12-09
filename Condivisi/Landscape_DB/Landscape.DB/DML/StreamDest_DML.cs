using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StreamDest
    {
        #region attributes
        int     _StreamDestID;
        int     _CamDeviceID;
        String  _DeviceName;
        int     _ViewID;
        String  _ViewName;
        int     _ViewLayoutWidth;
        int     _ViewLayoutHeight;
        String  _UdpIP;
        int     _UdpPort;
        String  _ScaledIP;
        int     _ScaledPort;
        int     _X;
        int     _Y;
        int     _Width;
        int     _Height;
        int     _CamWidth;
        int     _CamHeight;
        int     _ScaledX;
        int     _ScaledY;
        int     _ScaledWidth;
        int     _ScaledHeight;
        int     _StreamPort;
        bool    _Active;
        String  _ClientID;
        bool    _Playback;
        #endregion

        #region properties
        public int StreamDestID
        {
            get { return _StreamDestID; }
            set { _StreamDestID = value; }
        }
        public int CamDeviceID
        {
            get { return _CamDeviceID; }
            set { _CamDeviceID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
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
        public int ViewLayoutWidth
        {
            get { return _ViewLayoutWidth; }
            set { _ViewLayoutWidth = value; }
        }
        public int ViewLayoutHeight
        {
            get { return _ViewLayoutHeight; }
            set { _ViewLayoutHeight = value; }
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
        public String ScaledIP
        {
            get { return _ScaledIP; }
            set { _ScaledIP = value; }
        }
        public int ScaledPort
        {
            get { return _ScaledPort; }
            set { _ScaledPort = value; }
        }
        public int X
        {
            get { return _X; }
            set { _X = value; }
        }
        public int Y
        {
            get { return _Y; }
            set { _Y = value; }
        }
        public int Width
        {
            get { return _Width; }
            set { _Width = value; }
        }
        public int Height
        {
            get { return _Height; }
            set { _Height = value; }
        }
        public int CamWidth
        {
            get { return _CamWidth; }
            set { _CamWidth = value; }
        }
        public int CamHeight
        {
            get { return _CamHeight; }
            set { _CamHeight = value; }
        }
        public int ScaledX
        {
            get { return _ScaledX; }
            set { _ScaledX = value; }
        }
        public int ScaledY
        {
            get { return _ScaledY; }
            set { _ScaledY = value; }
        }
        public int ScaledWidth
        {
            get { return _ScaledWidth; }
            set { _ScaledWidth = value; }
        }
        public int ScaledHeight
        {
            get { return _ScaledHeight; }
            set { _ScaledHeight = value; }
        }
        public int StreamPort
        {
            get { return _StreamPort; }
            set { _StreamPort = value; }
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
        #endregion
    }
}
