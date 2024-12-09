using System;

namespace Landscape.DB.DML
{
    public class NotifyTime
    {
        #region attributes
        int _NotifyTimeID;
        string _NotifyTimeName;
        string _NotifyTimeHourStart;
        string _NotifyTimeHourEnd;
        bool? _NotifyTimeWeekDay1;
        bool? _NotifyTimeWeekDay2;
        bool? _NotifyTimeWeekDay3;
        bool? _NotifyTimeWeekDay4;
        bool? _NotifyTimeWeekDay5;
        bool? _NotifyTimeWeekDay6;
        bool? _NotifyTimeWeekDay7;
        bool? _NotifyTimeHoliday;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int NotifyTimeID
        {
            get { return _NotifyTimeID; }
            set { _NotifyTimeID = value; }
        }
        public string NotifyTimeName
        {
            get { return _NotifyTimeName; }
            set { _NotifyTimeName = value; }
        }
        public string NotifyTimeHourStart
        {
            get { return _NotifyTimeHourStart; }
            set { _NotifyTimeHourStart = value; }
        }
        public string NotifyTimeHourEnd
        {
            get { return _NotifyTimeHourEnd; }
            set { _NotifyTimeHourEnd = value; }
        }
        public bool? NotifyTimeWeekDay1
        {
            get { return _NotifyTimeWeekDay1; }
            set { _NotifyTimeWeekDay1 = value; }
        }
        public bool? NotifyTimeWeekDay2
        {
            get { return _NotifyTimeWeekDay2; }
            set { _NotifyTimeWeekDay2 = value; }
        }
        public bool? NotifyTimeWeekDay3
        {
            get { return _NotifyTimeWeekDay3; }
            set { _NotifyTimeWeekDay3 = value; }
        }
        public bool? NotifyTimeWeekDay4
        {
            get { return _NotifyTimeWeekDay4; }
            set { _NotifyTimeWeekDay4 = value; }
        }
        public bool? NotifyTimeWeekDay5
        {
            get { return _NotifyTimeWeekDay5; }
            set { _NotifyTimeWeekDay5 = value; }
        }
        public bool? NotifyTimeWeekDay6
        {
            get { return _NotifyTimeWeekDay6; }
            set { _NotifyTimeWeekDay6 = value; }
        }
        public bool? NotifyTimeWeekDay7
        {
            get { return _NotifyTimeWeekDay7; }
            set { _NotifyTimeWeekDay7 = value; }
        }
        public bool? NotifyTimeHoliday
        {
            get { return _NotifyTimeHoliday; }
            set { _NotifyTimeHoliday = value; }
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