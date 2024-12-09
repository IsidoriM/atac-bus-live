using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class ViewLayout
    {
        #region attributes
        int     _ViewLayoutID;
        String  _ViewLayoutName;
        String  _ViewLayoutDescr;
        int     _ViewLayoutWidth;
        int     _ViewLayoutHeight;
        int     _ViewLayoutFps;
        byte[]  _ViewLayoutThumb;
        #endregion

        #region properties
        public int ViewLayoutID
        {
            get { return _ViewLayoutID; }
            set { _ViewLayoutID = value; }
        }
        public String ViewLayoutName
        {
            get { return _ViewLayoutName; }
            set { _ViewLayoutName = value; }
        }
        public String ViewLayoutDescr
        {
            get { return _ViewLayoutDescr; }
            set { _ViewLayoutDescr = value; }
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
        public int ViewLayoutFps
        {
            get { return _ViewLayoutFps; }
            set { _ViewLayoutFps = value; }
        }
        public byte[] ViewLayoutThumb
        {
            get { return _ViewLayoutThumb; }
            set { _ViewLayoutThumb = value; }
        }
        #endregion
    }
}
