using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Page
    {
        #region attributes
        int     _PageID;
        String  _PageName;
        String  _PageDescr;
        int     _PageDeviceModelID;
        int     _PageDeviceTypeID;
        int     _PageDeviceID;
        int     _PageTestDeviceID;
        String  _PageLocationID;
        int     _TotalPages;
        int     _TotalCount;
        int     _PageScrollX;
        int     _PageScrollY;
        int     _PageLayout;
        bool    _PageGetParent;
        #endregion

        #region properties
        public int PageID
        {
            get { return _PageID; }
            set { _PageID = value; }
        }
        public String PageName
        {
            get { return _PageName; }
            set { _PageName = value; }
        }
        public String PageDescr
        {
            get { return _PageDescr; }
            set { _PageDescr = value; }
        }
        public int PageDeviceID
        {
            get { return _PageDeviceID; }
            set { _PageDeviceID = value; }
        }
        public int PageTestDeviceID
        {
            get { return _PageTestDeviceID; }
            set { _PageTestDeviceID = value; }
        }
        public String PageLocationID
        {
            get { return _PageLocationID; }
            set { _PageLocationID = value; }
        }
        public int PageDeviceTypeID
        {
            get { return _PageDeviceTypeID; }
            set { _PageDeviceTypeID = value; }
        }
        public int PageDeviceModelID
        {
            get { return _PageDeviceModelID; }
            set { _PageDeviceModelID = value; }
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
        public int PageScrollX
        {
            get { return _PageScrollX; }
            set { _PageScrollX = value; }
        }
        public int PageScrollY
        {
            get { return _PageScrollY; }
            set { _PageScrollY = value; }
        }
        public int PageLayout
        {
            get { return _PageLayout; }
            set { _PageLayout = value; }
        }
        public bool PageGetParent
        {
            get { return _PageGetParent; }
            set { _PageGetParent = value; }
        }
        #endregion
    }
}
