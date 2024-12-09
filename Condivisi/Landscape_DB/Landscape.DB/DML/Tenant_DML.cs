using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Tenant
    {
        #region attributes
        int?     _TenantID;
        int     _TenantThemeID;
        string  _TenantName;
        string  _ThemeName;
        string  _TenantDescr;
        byte[] _TenantImage;
        byte[] _TenantThumb;
        #endregion

        #region properties
        public int? TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        public string TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
        }
        public string TenantDescr
        {
            get { return _TenantDescr; }
            set { _TenantDescr = value; }
        }
        public int TenantThemeID
        {
            get { return _TenantThemeID; }
            set { _TenantThemeID = value; }
        }
        public string ThemeName
        {
            get { return _ThemeName; }
            set { _ThemeName = value; }
        }
        public byte[] TenantImage
        {
            get { return _TenantImage; }
            set { _TenantImage = value; }
        }
        public byte[] TenantThumb
        {
            get { return _TenantThumb; }
            set { _TenantThumb = value; }
        }
        #endregion
    }
}
