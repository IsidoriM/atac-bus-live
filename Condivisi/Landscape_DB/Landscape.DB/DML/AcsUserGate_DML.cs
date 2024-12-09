using System;

namespace Landscape.DB.DML
{
    public class AcsUserGate
    {


        #region attributes
        int _AcsBadgeID;
        string _AcsBadgeSN;
        string _AcsBadgeCode;

        int _AcsUserID;
        string _AcsUserName;
        string _AcsUserLastName;
        string _AcsUserEmail;

        int _DeviceID;
        string _DeviceName;

        int _LocationID;
        string _LocationName;

        int _AcsCategoryID;
        string _AcsCategoryName;

        int _AcsGateGroupID;
        string _AcsGateGroupName;

        int _AcsTimeID;
        string _AcsTimeName;
        string _AcsTimeHourStart;
        string _AcsTimeHourEnd;
        bool? _AcsTimeWeekDay1;
        bool? _AcsTimeWeekDay2;
        bool? _AcsTimeWeekDay3;
        bool? _AcsTimeWeekDay4;
        bool? _AcsTimeWeekDay5;
        bool? _AcsTimeWeekDay6;
        bool? _AcsTimeWeekDay7;
        bool? _AcsTimeHoliday;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }
        public string AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }
        public string AcsBadgeSN
        {
            get { return _AcsBadgeSN; }
            set { _AcsBadgeSN = value; }
        }
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        public string AcsUserName
        {
            get { return _AcsUserName; }
            set { _AcsUserName = value; }
        }
        public string AcsUserLastName
        {
            get { return _AcsUserLastName; }
            set { _AcsUserLastName = value; }
        }
        public string AcsUserEmail
        {
            get { return _AcsUserEmail; }
            set { _AcsUserEmail = value; }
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
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public int AcsCategoryID
        {
            get { return _AcsCategoryID; }
            set { _AcsCategoryID = value; }
        }
        public string AcsCategoryName
        {
            get { return _AcsCategoryName; }
            set { _AcsCategoryName = value; }
        }
        public int AcsGateGroupID
        {
            get { return _AcsGateGroupID; }
            set { _AcsGateGroupID = value; }
        }
        public string AcsGateGroupName
        {
            get { return _AcsGateGroupName; }
            set { _AcsGateGroupName = value; }
        }
        public int AcsTimeID
        {
            get { return _AcsTimeID; }
            set { _AcsTimeID = value; }
        }
        public string AcsTimeName
        {
            get { return _AcsTimeName; }
            set { _AcsTimeName = value; }
        }
        public string AcsTimeHourStart
        {
            get { return _AcsTimeHourStart; }
            set { _AcsTimeHourStart = value; }
        }
        public string AcsTimeHourEnd
        {
            get { return _AcsTimeHourEnd; }
            set { _AcsTimeHourEnd = value; }
        }
        public bool? AcsTimeWeekDay1
        {
            get { return _AcsTimeWeekDay1; }
            set { _AcsTimeWeekDay1 = value; }
        }
        public bool? AcsTimeWeekDay2
        {
            get { return _AcsTimeWeekDay2; }
            set { _AcsTimeWeekDay2 = value; }
        }
        public bool? AcsTimeWeekDay3
        {
            get { return _AcsTimeWeekDay3; }
            set { _AcsTimeWeekDay3 = value; }
        }
        public bool? AcsTimeWeekDay4
        {
            get { return _AcsTimeWeekDay4; }
            set { _AcsTimeWeekDay4 = value; }
        }
        public bool? AcsTimeWeekDay5
        {
            get { return _AcsTimeWeekDay5; }
            set { _AcsTimeWeekDay5 = value; }
        }
        public bool? AcsTimeWeekDay6
        {
            get { return _AcsTimeWeekDay6; }
            set { _AcsTimeWeekDay6 = value; }
        }
        public bool? AcsTimeWeekDay7
        {
            get { return _AcsTimeWeekDay7; }
            set { _AcsTimeWeekDay7 = value; }
        }
        public bool? AcsTimeHoliday
        {
            get { return _AcsTimeHoliday; }
            set { _AcsTimeHoliday = value; }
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
