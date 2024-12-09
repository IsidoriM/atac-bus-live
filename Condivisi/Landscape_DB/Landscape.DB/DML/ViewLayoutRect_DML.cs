using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class ViewLayoutRect
    {
        #region attributes
        int     _ViewLayoutRectID;
        int     _ViewLayoutViewLayoutID;
        float   _ViewLayoutRectX;
        float   _ViewLayoutRectY;
        float   _ViewLayoutRectWidth;
        float   _ViewLayoutRectHeight;
        #endregion

        #region properties
        public int ViewLayoutRectID
        {
            get { return _ViewLayoutRectID; }
            set { _ViewLayoutRectID = value; }
        }
        public int ViewLayoutViewLayoutID
        {
            get { return _ViewLayoutViewLayoutID; }
            set { _ViewLayoutViewLayoutID = value; }
        }
        public float ViewLayoutRectX
        {
            get { return _ViewLayoutRectX; }
            set { _ViewLayoutRectX = value; }
        }
        public float ViewLayoutRectY
        {
            get { return _ViewLayoutRectY; }
            set { _ViewLayoutRectY = value; }
        }
        public float ViewLayoutRectWidth
        {
            get { return _ViewLayoutRectWidth; }
            set { _ViewLayoutRectWidth = value; }
        }
        public float ViewLayoutRectHeight
        {
            get { return _ViewLayoutRectHeight; }
            set { _ViewLayoutRectHeight = value; }
        }
        #endregion
    }
}
