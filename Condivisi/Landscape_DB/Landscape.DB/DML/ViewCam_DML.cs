using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class ViewCam
    {
        #region attributes
        int     _ViewCamID;
        int     _DeviceID;
        String  _DeviceName;
        int     _ViewCamViewID;
        int     _ViewCamViewLayoutRectID;
        int     _ViewCamCamDeviceID;
        float   _ViewLayoutRectX;
        float   _ViewLayoutRectY;
        float   _ViewLayoutRectWidth;
        float   _ViewLayoutRectHeight;
        bool    _Ptz;
        #endregion

        #region properties
        public int ViewCamID
        {
            get { return _ViewCamID; }
            set { _ViewCamID = value; }
        }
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
        public int ViewCamViewID
        {
            get { return _ViewCamViewID; }
            set { _ViewCamViewID = value; }
        }
        public int ViewCamViewLayoutRectID
        {
            get { return _ViewCamViewLayoutRectID; }
            set { _ViewCamViewLayoutRectID = value; }
        }
        public int ViewCamCamDeviceID
        {
            get { return _ViewCamCamDeviceID; }
            set { _ViewCamCamDeviceID = value; }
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
        public bool Ptz
        {
            get { return _Ptz; }
            set { _Ptz = value; }
        }
        #endregion
    }
}
