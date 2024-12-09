using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AlarmsCommand
    {
        #region attributes
        int _AlarmCommandsID;
		int _LocationID;
        string _LocationName;
        int _SiteID;
        string _SiteName;
		int _DeviceID;
        string _DeviceName;
		int _AttribID;
        string _AttribName;
		int _MultiAttribStateID;
        string _MultiAttribStateName;
		int _CommandDeviceID;
        string _CommandDeviceName;
        int _CommandTypeID;
        string _CommandTypeName;
        string _CommandButtonText;
        string _CommandInfoText;
        string _CommandConfirmText;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AlarmCommandsID
        {
            get { return _AlarmCommandsID; }
            set { _AlarmCommandsID = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public string LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public string SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public string DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public string AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public string MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public int CommandDeviceID
        {
            get { return _CommandDeviceID; }
            set { _CommandDeviceID = value; }
        }
        public string CommandDeviceName
        {
            get { return _CommandDeviceName; }
            set { _CommandDeviceName = value; }
        }
        public int CommandTypeID
        {
            get { return _CommandTypeID; }
            set { _CommandTypeID = value; }
        }
        public string CommandTypeName
        {
            get { return _CommandTypeName; }
            set { _CommandTypeName = value; }
        }
        public string CommandButtonText
        {
            get { return _CommandButtonText; }
            set { _CommandButtonText = value; }
        }
        public string CommandInfoText
        {
            get { return _CommandInfoText; }
            set { _CommandInfoText = value; }
        }
        public string CommandConfirmText
        {
            get { return _CommandConfirmText; }
            set { _CommandConfirmText = value; }
        }
        public int TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }
        public int TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        #endregion
    }
}
