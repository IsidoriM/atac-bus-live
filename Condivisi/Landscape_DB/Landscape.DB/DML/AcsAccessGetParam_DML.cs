using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AcsAccessGetParam
    {
        #region attributes
        int         _AcsUserID;
        int         _DeviceID;
        DateTime?   _DateFrom;
        DateTime?   _DateTo;
        int         _AcsBadgeID;
        int         _AcsGateGroupID;
        int         _AcsCategoryID;
        int         _AcsEventID;
        int         _LocationID;
        int         _SiteID;
        int         _AcsAreaID;
        int[]       _Tenants;
        int         _ShowAttribs;
        int         _PageNumber;
        int         _PageSize;
        #endregion

        #region properties
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public DateTime? DateFrom
        {
            get { return _DateFrom; }
            set { _DateFrom = value; }
        }
        public DateTime? DateTo
        {
            get { return _DateTo; }
            set { _DateTo = value; }
        }
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }
        public int AcsGateGroupID
        {
            get { return _AcsGateGroupID; }
            set { _AcsGateGroupID = value; }
        }
        public int AcsCategoryID
        {
            get { return _AcsCategoryID; }
            set { _AcsCategoryID = value; }
        }
        public int AcsEventID
        {
            get { return _AcsEventID; }
            set { _AcsEventID = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public int AcsAreaID
        {
            get { return _AcsAreaID; }
            set { _AcsAreaID = value; }
        }
        public int[] Tenants
        {
            get { return _Tenants; }
            set { _Tenants = value; }
        }
        public int ShowAttribs
        {
            get { return _ShowAttribs; }
            set { _ShowAttribs = value; }
        }
        public int PageNumber
        {
            get { return _PageNumber; }
            set { _PageNumber = value; }
        }
        public int PageSize
        {
            get { return _PageSize; }
            set { _PageSize = value; }
        }

        #endregion
    }
}
