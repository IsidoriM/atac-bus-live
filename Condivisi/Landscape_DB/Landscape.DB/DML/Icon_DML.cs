using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Icon
    {
        #region attributes
        int?    _IconID;
        String  _IconName;
        String  _IconDescr;
        Byte[]  _IconImg;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? IconID
        {
            get { return _IconID; }
            set { _IconID = value; }
        }
        public String IconName
        {
            get { return _IconName; }
            set { _IconName = value; }
        }
        public String IconDescr
        {
            get { return _IconDescr; }
            set { _IconDescr = value; }
        }
        public Byte[] IconImg
        {
            get { return _IconImg; }
            set { _IconImg = value; }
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
