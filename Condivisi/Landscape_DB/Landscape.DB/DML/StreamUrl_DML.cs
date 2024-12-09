using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StreamUrl
    {
        #region attributes
        String  _DeviceName;
        String  _StreamName;
        String  _Url;
        int     _Width;
        int     _Height;
        int     _Fps;
        bool    _Ptz;
        #endregion

        #region properties
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String StreamName
        {
            get { return _StreamName; }
            set { _StreamName = value; }
        }
        public String Url
        {
            get { return _Url; }
            set { _Url = value; }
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
        public int Fps
        {
            get { return _Fps; }
            set { _Fps = value; }
        }
        public bool Ptz
        {
            get { return _Ptz; }
            set { _Ptz = value; }
        }
        #endregion
    }
}
