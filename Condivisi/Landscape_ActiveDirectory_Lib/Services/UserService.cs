using Landscape.ActiveDirectory.Lib.Models;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;

namespace Landscape.ActiveDirectory.Lib.Services
{
    public class UserService
    {
        private readonly ActiveDirectoryConfigService configService;

        public UserService(ActiveDirectoryConfigService configService)
        {
            this.configService = configService ?? throw new ArgumentNullException(nameof(configService));
        }

        public bool ValidateCredentials(string username, string password)
        {
            //            using (var pc = new PrincipalContext(ContextType.Domain, this.configService.GetDomain()))
            using (var pc = this.configService.GetDomainPrincipalContext())
            {
                var result = pc.ValidateCredentials(username, password);
                return result;
            }
        }


        // https://dzone.com/articles/getting-started-active
        public List<User> GetADUsers()
        {
            try
            {
                var lstADUsers = new List<User>();
                var search = configService.GetSearcher();

                search.Filter = "(&(objectClass=user)(objectCategory=person))";
                //search.Filter = "(sn=users)";
                search.PropertiesToLoad.Add("samAccountName");
                search.PropertiesToLoad.Add("mail");
                search.PropertiesToLoad.Add("userGroup");
                search.PropertiesToLoad.Add("cn");//first name
                search.PropertiesToLoad.Add("displayName");//first name

                search.Sort = new SortOption("displayName", SortDirection.Descending);
                search.VirtualListView = new DirectoryVirtualListView(1, 0, 2);

                SearchResult result;
                var resultCol = search.FindAll();
                if (resultCol != null)
                {
                    for (int counter = 0; counter < resultCol.Count; counter++)
                    {
                        string UserNameEmailString = string.Empty;
                        result = resultCol[counter];
                        if (/*result.Properties.Contains("samAccountName") &&*/
                                 result.Properties.Contains("mail") &&
                            result.Properties.Contains("displayName"))
                        {
                            var objSurveyUsers = new User();
                            objSurveyUsers.Email = result.GetPropertyValue("mail") + "^" + result.GetPropertyValue("displayName");
                            objSurveyUsers.UserName = result.GetPropertyValue("samAccountName");
                            objSurveyUsers.DisplayName = result.GetPropertyValue("displayName");
                            lstADUsers.Add(objSurveyUsers);
                        }
                    }
                }
                return lstADUsers;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// scansione di tutte le proprietà: prima fa una ricerca di tutti i tipi utente
        /// poi usa l'adsPath per recuperare tutto l'oggetto e legggeren tutte le propeir
        /// </summary>
        public List<Dictionary<string, string>> ScanUserProperties()
        {
            var result = new List<Dictionary<string, string>>();

            var search = configService.GetSearcher();
            //search.Filter = "(&(objectClass=user)(objectCategory=person))";
            search.Filter = "(&(objectClass=user))";
            var resultCol = search.FindAll();
            if (resultCol != null)
            {
                for (int counter = 0; counter < resultCol.Count; counter++)
                {
                    SearchResult row = resultCol[counter];
                    var adsPath = (String)row.Properties["adspath"][0];

                    //var deUser = new DirectoryEntry(adsPath);
                    var deUser = configService.GetDirectoryEntry(adsPath);

                    var userDictionary = new Dictionary<string, string>();
                    result.Add(userDictionary);
                    foreach (string property in deUser.Properties.PropertyNames)
                    {
                        //Console.WriteLine("\t{0} : {1} ", property, deUser.Properties[property][0]);
                        userDictionary[property] = deUser.Properties[property][0].ToString();
                    }
                }
            }
            return result;
        }

        public bool ValidateNodeCredentials(string username, string password)
        {
            //            using (var pc = new PrincipalContext(ContextType.Domain, this.configService.GetDomain()))
            using (var pc = this.configService.GetDomainNodePrincipalContext())
            {
                var result = pc.ValidateCredentials(username, password);
                return result;
            }
        }

        public UserPrincipal GetUserPrinciapal(string userName)
        {
            var result = new List<string>();
            using (var context = this.configService.GetDomainPrincipalContext())
            {
                return UserPrincipal.FindByIdentity(context, userName);
            }



        }
        public UserADProp GetUserADProp(string userName)
        {
            using (var context = this.configService.GetDomainPrincipalContext())
            {
                var user = UserPrincipal.FindByIdentity(context, userName);
                if (user != null)
                {



                    var result = new UserADProp();
                    result.Name = user.Name;
                    result.Surname = user.Surname;
                    result.EmailAddress = user.EmailAddress;
                    result.DisplayName = user.DisplayName;
                    result.DistinguishedName = user.DistinguishedName;
                    result.GivenName = user.GivenName;
                    result.SamAccountName = user.SamAccountName;
                    result.UserPrincipalName = user.UserPrincipalName;
                    return result;
                }
                return null;
            }



        }



        public class UserADProp
        {
            public string Name { get; set; }
            public string Surname { get; set; }
            public string EmailAddress { get; set; }
            public string DisplayName { get; set; }
            public string DistinguishedName { get; set; }
            public string GivenName { get; set; }
            public string SamAccountName { get; set; }
            public string UserPrincipalName { get; set; }
        }
    }
}
