using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public enum CameraFrameError
    {
        CAM_NOERROR = 0,
        CAM_OFFLINE = 1,
        CAM_INVALID_URL = 2,
        CAM_ACCESS_DENIED = 3,
        CAM_GENERIC_ERROR = 4,
        CAM_INVALID_PARAM = 5,
        CAM_FRAME_OUTDATED = 6
    }

    public class CameraFrame
    {
        #region attributes
        int                     _CameraFrameDeviceID;
        int                     _CameraFrameDurationMs;
        int                     _CameraFrameWidth;
        int                     _CameraFrameHeight;
        DateTime                _CameraFrameDate;
        List<byte[]>            _CameraFrames;
        CameraFrameError        _CameraFrameErrorCode;
                    
        #endregion

        #region properties
        public int CameraFrameDeviceID
        {
            get { return _CameraFrameDeviceID; }
            set { _CameraFrameDeviceID = value; }
        }
        public int CameraFrameDurationMs
        {
            get { return _CameraFrameDurationMs; }
            set { _CameraFrameDurationMs = value; }
        }
        public int CameraFrameWidth
        {
            get { return _CameraFrameWidth; }
            set { _CameraFrameWidth = value; }
        }
        public int CameraFrameHeight
        {
            get { return _CameraFrameHeight; }
            set { _CameraFrameHeight = value; }
        }
        public CameraFrameError CameraFrameErrorCode
        {
            get { return _CameraFrameErrorCode; }
            set { _CameraFrameErrorCode = value; }
        }
        public DateTime CameraFrameDate
        {
            get { return _CameraFrameDate; }
            set { _CameraFrameDate = value; }
        }
        public List<byte[]> CameraFrames
        {
            get { return _CameraFrames; }
            set { _CameraFrames = value; }
        }
        #endregion
    }
}
