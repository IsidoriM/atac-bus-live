using System;
using System.Collections.Generic;
using Landscape.DB.DML;

namespace Landscape.Server.Models
{
    // Modelli restituiti dalle azioni AccountController.

    public class ExternalLoginViewModel
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string State { get; set; }
    }

    public class ManageInfoViewModel
    {
        public string LocalLoginProvider { get; set; }
        public string UserName { get; set; }
        public IEnumerable<UserLoginInfoViewModel> Logins { get; set; }
        public IEnumerable<ExternalLoginViewModel> ExternalLoginProviders { get; set; }
    }

    public class UserInfoViewModel
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public String UserSurname { get; set; }
        public String UserGivenName { get; set; }
        public bool HasRegistered { get; set; }
        public string LoginProvider { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public bool CommandsEnabled { get; set; }
        public bool MaskPrivacy { get; set; }
        public bool PwdChangeRequired { get; set; }
        public int TenantID { get; set; }
        public bool VrReception { get; set; }
        public List<Tenant> Tenants { get; set; }
    }

    public class UserLoginInfoViewModel
    {
        public string LoginProvider { get; set; }
        public string ProviderKey { get; set; }
    }
}
