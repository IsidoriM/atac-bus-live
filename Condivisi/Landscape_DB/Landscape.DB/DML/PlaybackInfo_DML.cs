using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class CamRecCommandParam
    {
        #region attributes
        int     _StatusHistoryID;
        int     _PreTime;
        int     _PostTime;
        #endregion

        #region properties
        public int StatusHistoryID
        {
            get { return _StatusHistoryID; }
            set { _StatusHistoryID = value; }
        }
        public int PreTime
        {
            get { return _PreTime; }
            set { _PreTime = value; }
        }
        public int PostTime
        {
            get { return _PostTime; }
            set { _PostTime = value; }
        }
        #endregion
    }

    public class PlaybackFile
    {
        #region attributes
        int     _DeviceID;
        String  _DeviceName;
        String  _FileName;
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
        public String FileName
        {
            get { return _FileName; }
            set { _FileName = value; }
        }
        #endregion
    }

    public class PlaybackAlarmInfo
    {
        #region attributes
        int                 _StatusHistoryID;
        DateTime            _StatusHistoryDate;
        int                 _AttribID;
        String              _AttribName;
        int                 _MultiAttribStateID;
        String              _MultiAttribStateName;
        int                 _DeviceID;
        String              _DeviceName;
        int                 _DeviceTypeID;
        int                 _CameraCount;
        String              _DeviceTypeName;
        String              _StatePriorityColorBg;
        String              _StatePriorityColorText;
        #endregion

        #region properties
        public int StatusHistoryID
        {
            get { return _StatusHistoryID; }
            set { _StatusHistoryID = value; }
        }
        public DateTime StatusHistoryDate
        {
            get { return _StatusHistoryDate; }
            set { _StatusHistoryDate = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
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
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public int CameraCount
        {
            get { return _CameraCount; }
            set { _CameraCount = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public String StatePriorityColorBg
        {
            get { return _StatePriorityColorBg; }
            set { _StatePriorityColorBg = value; }
        }
        public String StatePriorityColorText
        {
            get { return _StatePriorityColorText; }
            set { _StatePriorityColorText = value; }
        }
        #endregion
    }

    public class PlaybackInfo
    {
        #region attributes
        PlaybackAlarmInfo   _Info;
        List<PlaybackFile>  _Files = new List<PlaybackFile>();
        #endregion

        #region properties
        public PlaybackAlarmInfo Info
        {
            get { return _Info; }
            set { _Info = value; }
        }
        public List<PlaybackFile> Files
        {
            get { return _Files; }
            set { _Files = value; }
        }
        #endregion
    }
}
