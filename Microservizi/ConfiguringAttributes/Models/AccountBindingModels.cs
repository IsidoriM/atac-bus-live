using System;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Landscape.ConfiguringAttributes.Models
{
    // Modelli utilizzati come parametri per le azioni AccountController.


    public class LoginViewModel
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }
    }

    [Serializable]
    public class RegisterResultModel
    {
        public string ErrorMessage { get; set; }
        public string UserId { get; set; }
    }

    //RolesViewModel
    public class RoleViewModel
    {
        [Display(Name = "Id")]
        public string Id { get; set; }

        [Display(Name = "RoleName")]
        public string RoleName { get; set; }
    }

    public class AddExternalLoginBindingModel
    {
        [Required]
        [Display(Name = "Token di accesso esterno")]
        public string ExternalAccessToken { get; set; }
    }

    public class ChangePasswordBindingModel
    {
        [Required]
        [Display(Name = "Id utente")]
        public string UserId { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password corrente")]
        public string OldPassword { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "La lunghezza di {0} deve essere di almeno {2} caratteri.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Nuova password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Conferma nuova password")]
        [Compare("NewPassword", ErrorMessage = "La nuova password e la password di conferma non corrispondono.")]
        public string ConfirmPassword { get; set; }
    }

    public class ChangeRoleBindingModel
    {
        [Required]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Required]
        [Display(Name = "RoleNow")]
        public string RoleNow { get; set; }

        [Required]
        [Display(Name = "RoleNew")]
        public string RoleNew { get; set; }
    }

    public class RegisterBindingModel
    {
        public string UserName { get; set; }
        public string GivenName { get; set; }
        public string FiscalCode { get; set; }
        public string Surname { get; set; }
        public string RoleName { get; set; }
        public int RoleID { get; set; }
        public string UserEmail { get; set; }
        public string UserEmail2 { get; set; }
        public string UserCompany { get; set; }
        public string UserPhone { get; set; }
        public string UserPhone2 { get; set; }
        public string UserNotes { get; set; }
        public string Password { get; set; }
        public bool UserMaskPrivacy { get; set; }
        public bool UserPwdChangeRequired { get; set; }
        public int TenantID { get; set; }
        public int[] TenantsUpd { get; set; }
        public int[] AcsBadgeClassificationUpd { get; set; }

        public DateTime ?UserExpireDate { get; set; }
        public string UserIdentCode { get; set; }

        public String UserNotifyEmail { get; set; }
        public String UserNotifySms { get; set; }
        public String UserNotifyTelegram { get; set; }
        public bool UserNotifyEmailOn { get; set; }
        public bool UserNotifySmsOn { get; set; }
        public bool UserNotifyTelegramOn { get; set; }
        public bool UserVirtualReception { get; set; }
    }

    public class RegisterExternalBindingModel
    {
        [Required]
        [Display(Name = "Nome utente")]
        public string UserName { get; set; }
    }

    public class RemoveLoginBindingModel
    {
        [Required]
        [Display(Name = "Provider di accesso")]
        public string LoginProvider { get; set; }

        [Required]
        [Display(Name = "Chiave provider")]
        public string ProviderKey { get; set; }
    }

    public class SetPasswordBindingModel
    {
        [Required]
        [StringLength(100, ErrorMessage = "La lunghezza di {0} deve essere di almeno {2} caratteri.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Nuova password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Conferma nuova password")]
        [Compare("NewPassword", ErrorMessage = "La nuova password e la password di conferma non corrispondono.")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginUserByISRequest
    {
        /// <summary>
        /// ID Utente
        /// </summary>
        [Required]
        public String Username { get; set; }

        /// <summary>
        /// Password
        /// </summary>
        [Required]
        public String Password { get; set; }
    }

    public class LoginUserByISResponse
    {
        /// <summary>
        /// ruoli utente
        /// </summary>
        public String Roles { get; set; }

        /// <summary>
        /// valore true se l'utente deve cambiare password 
        /// </summary>
        public bool ChangePassword { get; set; }


        /// <summary>
        /// Tenant utente
        /// </summary>
        public String Tenant { get; set; }

        /// <summary>
        /// campo info per informazioni esito response
        /// </summary>

        public String Info { get; set; }

        /// <summary>
        /// campo email
        /// </summary>

        public String Email { get; set; }
    }

    public class ChangePasswordISRequest
    {
        /// <summary>
        /// ID Utente
        /// </summary>
        [Required]
        public String Username { get; set; }

        /// <summary>
        /// Old Password
        /// </summary>
        [Required]
        public String OldPassword { get; set; }
        /// <summary>
        /// New Password
        /// </summary>
        [Required]
        public String NewPassword { get; set; }
    }

}

   