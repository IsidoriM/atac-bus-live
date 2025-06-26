using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class UserLog
    {
        #region attributes
        [Key]
        int         _UserLogUserID;
        DateTime    _UserLogDate;
        int         _UserLogDeviceID;
        String      _UserLogName;
        String      _DeviceName;
        String      _DeviceTypeName;
        String      _SiteName;
        String      _LocationName;
        String      _UserName;
        String      _UserDescr;
        int         _TotalCount;
        int         _TotalPages;
        #endregion

        #region properties
        public int UserLogUserID
        {
            get { return _UserLogUserID; }
            set { _UserLogUserID = value; }
        }
        public DateTime UserLogDate
        {
            get { return _UserLogDate; }
            set { _UserLogDate = value; }
        }
        public int UserLogDeviceID
        {
            get { return _UserLogDeviceID; }
            set { _UserLogDeviceID = value; }
        }
        public String UserLogName
        {
            get { return _UserLogName; }
            set { _UserLogName = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public String UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        public String UserDescr
        {
            get { return _UserDescr; }
            set { _UserDescr = value; }
        }
        public int TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        public int TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }
        #endregion
    }
}
