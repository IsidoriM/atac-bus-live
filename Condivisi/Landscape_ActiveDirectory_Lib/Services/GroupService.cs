using Landscape.ActiveDirectory.Lib.Models;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.ActiveDirectory.Lib.Services
{
    public class GroupService
    {
        private readonly ActiveDirectoryConfigService configService;

        public GroupService(ActiveDirectoryConfigService configService)
        {
            this.configService = configService ?? throw new ArgumentNullException(nameof(configService));
        }

        public void Create(string ouPath, string name)
        {
            if (!DirectoryEntry.Exists("LDAP://CN=" + name + "," + ouPath))
            {
                try
                {
                    var entry = this.configService.GetDirectoryEntry("LDAP://" + ouPath);
                    var group = entry.Children.Add("CN=" + name, "group");
                    group.Properties["sAmAccountName"].Value = name;
                    group.CommitChanges();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message.ToString());
                }
            }
            else { Console.WriteLine(ouPath + " already exists"); }
        }

        public void Delete(string ouPath, string groupPath)
        {
            if (DirectoryEntry.Exists("LDAP://" + groupPath))
            {
                try
                {
                    var entry = this.configService.GetDirectoryEntry("LDAP://" + ouPath);
                    var group = this.configService.GetDirectoryEntry("LDAP://" + groupPath);
                    entry.Children.Remove(group);
                    group.CommitChanges();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message.ToString());
                }
            }
            else
            {
                Console.WriteLine(ouPath + " doesn't exist");
            }
        }

        public IList<Group> GetGroups()
        {
            // create your domain context
            var ctx = this.configService.GetDomainPrincipalContext(); // new PrincipalContext(ContextType.Domain);

            // define a "query-by-example" principal - here, we search for a GroupPrincipal 
            var qbeGroup = new GroupPrincipal(ctx);

            // create your principal searcher passing in the QBE principal    
            var srch = new PrincipalSearcher(qbeGroup);

            var groupList = new List<Group>();
            // find all matches
            foreach (var found in srch.FindAll())
            {
                // do whatever here - "found" is of type "Principal" - it could be user, group, computer.....          
                var gruppo = new Group();
                gruppo.Description = found.Description;
                gruppo.Name = found.Name;
                groupList.Add(gruppo);

            }
            return groupList;
        }

        public IEnumerable<UserWithGroups> getUsersWithGroups()
        {
            //using (var context = new PrincipalContext(ContextType.Domain, 
            //    this.configService.GetDomain(), this.configService.UserName, this.configService.Password))
            using (var context = this.configService.GetDomainPrincipalContext())
            {
                using (var searcher = new PrincipalSearcher(new UserPrincipal(context)))
                {
                    var users = new List<UserWithGroups>();

                    foreach (var result in searcher.FindAll())
                    {
                        var de = result.GetUnderlyingObject() as DirectoryEntry;
                        //var SID = WindowsIdentity.GetCurrent().User.ToString();


                        // find a user
                        var user = UserPrincipal.FindByIdentity(context, de.Properties["samAccountName"].Value.ToString());

                        var userWithGroups = new UserWithGroups();
                        userWithGroups.UserName = user.DisplayName;
                        users.Add(userWithGroups);

                        if (user != null)
                        {
                            // get the user's groups
                            var groups = user.GetAuthorizationGroups();

                            foreach (GroupPrincipal group in groups)
                            {
                                //Console.WriteLine("User: " + user + " is in Group: " + group);
                                userWithGroups.Groups.Add(group.Name);
                            }


                        }
                    }

                    return users;
                }
            }

        }

        public IEnumerable<string> GetUserGroups(string userName)
        {
            var result = new List<string>();
            using (var context = this.configService.GetDomainPrincipalContext())
            {
                var user = UserPrincipal.FindByIdentity(context, userName);
                if (user == null)
                {
                    Console.WriteLine("non trovato ");
                }
                else
                {
                    Console.WriteLine("trovato");
                    var groups = user.GetAuthorizationGroups();

                    foreach (GroupPrincipal group in groups)
                    {
                        result.Add(group.Name);
                        //Console.WriteLine("User: " + user + " is in Group: " + group);
                    }
                }
            }
            return result;
        }

    }
}
