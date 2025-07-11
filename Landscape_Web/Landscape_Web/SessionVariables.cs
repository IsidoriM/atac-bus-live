using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Landscape.DB.DML;

namespace Landscape.Web
{
    [Serializable]
    public class SessionVariables
    {
        public String Username { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public int SiteID { get; set; }
        public string PrivateIP { get; set; }
        public List<AuthUserFunction> SecurityView { get; set; }

        public String UserSurname { get; set; }
        public String UserGivenName { get; set; }
        public String ClientID { get; set; }
        public SiteInfo SiteInfo {get; set;}
        public String Temp { get; set; }
        public bool CommandsEnabled { get; set; }
        public bool MaskPrivacy { get; set; }
        public bool PwdChangeRequired { get; set; }
        public bool VrReception { get; set; }

        public int TenantID { get; set; }
        public List<Tenant> Tenants { get; set; }

        public SessionVariables()
        { }

        public SessionVariables(int _UserID, String _Username, string _UserGivenName, string _UserSurname, int _RoleID, string _RoleName, int _SiteID, SiteInfo _SiteInfo,
                                String _ClientID, bool _CommandsEnabled, bool _MaskPrivacy, bool _PwdChangeRequired,
                                int _TenantID, List<Tenant> _Tenants, bool _UserVirtualReception, string privateIP, List<AuthUserFunction> jsonSecurity)
        {
            UserID = _UserID;
            Username = _Username;
            RoleID = _RoleID;
            RoleName = _RoleName;
            SiteID = _SiteID;
            UserGivenName = _UserGivenName;
            UserSurname = _UserSurname;
            SiteInfo = _SiteInfo;
            ClientID = _ClientID;

            Temp = null;
            CommandsEnabled = _CommandsEnabled;
            MaskPrivacy = _MaskPrivacy;
            PwdChangeRequired = _PwdChangeRequired;
            TenantID = _TenantID;
            Tenants = _Tenants;
            VrReception = _UserVirtualReception;
            PrivateIP = privateIP;
            SecurityView = jsonSecurity;
        }
    }
}