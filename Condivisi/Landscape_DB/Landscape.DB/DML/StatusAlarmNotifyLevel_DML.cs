using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusAlarmNotifyLevel
    {
        #region attributes
        int _StatusID;
        int _StatusStatusHistoryID;
        int _DeviceID;
        String _DeviceName;
        int _MultiAttribID;
        String _MultiAttribName;
        int _MultiAttribStateID;
        String _MultiAttribStateName;
        int _NotifyLevelID;
        int _NotifyActionID;
        String _NotifyActionName;
        bool _StatusNotified;
        string _UserName;
        string _UserNotifyEmail;
        bool _UserNotifyEmailOn;
        string _UserNotifySms;
        bool _UserNotifySmsOn;
        String _UserNotifyTelegram;
        bool _UserNotifyTelegramOn;
        bool _AlarmIsCleared; // allarme rientrato
        bool _TimeSlotOk; // l'ora corrente si trova nella fascia oraria delle notifiche
        #endregion

        #region properties
        public int StatusID
        {
            get { return _StatusID; }
            set { _StatusID = value; }
        }
        public int StatusStatusHistoryID
        {
            get { return _StatusStatusHistoryID; }
            set { _StatusStatusHistoryID = value; }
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
        public int MultiAttribID
        {
            get { return _MultiAttribID; }
            set { _MultiAttribID = value; }
        }
        public String MultiAttribName
        {
            get { return _MultiAttribName; }
            set { _MultiAttribName = value; }
        }
        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public int NotifyLevelID
        {
            get { return _NotifyLevelID; }
            set { _NotifyLevelID = value; }
        }
        public int NotifyActionID
        {
            get { return _NotifyActionID; }
            set { _NotifyActionID = value; }
        }
        public String NotifyActionName
        {
            get { return _NotifyActionName; }
            set { _NotifyActionName = value; }
        }
        public bool StatusNotified
        {
            get { return _StatusNotified; }
            set { _StatusNotified = value; }
        }

        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        public string UserNotifyEmail
        {
            get { return _UserNotifyEmail; }
            set { _UserNotifyEmail = value; }
        }
        public bool UserNotifyEmailOn
        {
            get { return _UserNotifyEmailOn; }
            set { _UserNotifyEmailOn = value; }
        }
        public string UserNotifySms
        {
            get { return _UserNotifySms; }
            set { _UserNotifySms = value; }
        }
        public bool UserNotifySmsOn
        {
            get { return _UserNotifySmsOn; }
            set { _UserNotifySmsOn = value; }
        }
        public String UserNotifyTelegram
        {
            get { return _UserNotifyTelegram; }
            set { _UserNotifyTelegram = value; }
        }
        public bool UserNotifyTelegramOn
        {
            get { return _UserNotifyTelegramOn; }
            set { _UserNotifyTelegramOn = value; }
        }
        public bool AlarmIsCleared
        {
            get { return _AlarmIsCleared; }
            set { _AlarmIsCleared = value; }
        }
        public bool TimeSlotOk
        {
            get { return _TimeSlotOk; }
            set { _TimeSlotOk = value; }
        }
        #endregion
    }
}
