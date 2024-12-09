using System;

namespace Landscape.DB.DML
{
    public class AcsHoliday
    {
        #region attributes
        int _AcsHolidayID;
        string _AcsHolidayName;
        int? _AcsHolidayYear;
        int _AcsHolidayMonth;
        int _AcsHolidayDay;
        int _AcsHolidayCityID;
        int _AcsHolidayTenantID;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsHolidayID
        {
            get { return _AcsHolidayID; }
            set { _AcsHolidayID = value; }
        }
        public string AcsHolidayName
        {
            get { return _AcsHolidayName; }
            set { _AcsHolidayName = value; }
        }
        public int? AcsHolidayYear
        {
            get { return _AcsHolidayYear; }
            set { _AcsHolidayYear = value; }
        }
        public int AcsHolidayMonth
        {
            get { return _AcsHolidayMonth; }
            set { _AcsHolidayMonth = value; }
        }
        public int AcsHolidayDay
        {
            get { return _AcsHolidayDay; }
            set { _AcsHolidayDay = value; }
        }
        public int AcsHolidayCityID
        {
            get { return _AcsHolidayCityID; }
            set { _AcsHolidayCityID = value; }
        }
        public int AcsHolidayTenantID
        {
            get { return _AcsHolidayTenantID; }
            set { _AcsHolidayTenantID = value; }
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