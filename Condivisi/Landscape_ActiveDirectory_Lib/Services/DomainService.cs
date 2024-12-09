using System;
using System.Collections;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.ActiveDirectory.Lib.Services
{
    public class DomainService
    {
        private readonly ActiveDirectoryConfigService configService;

        public DomainService(ActiveDirectoryConfigService configService)
        {
            this.configService = configService ?? throw new ArgumentNullException(nameof(configService));
        }

        public List<string> EnumerateDomains()
        {
            var alDomains = new List<string>();
            var currentForest = Forest.GetCurrentForest();
            var myDomains = currentForest.Domains;

            foreach (Domain objDomain in myDomains)
            {
                alDomains.Add(objDomain.Name);
            }
            return alDomains;
        }

        public List<string> EnumerateCatalogs()
        {
            var alGCs = new List<string>();
            Forest currentForest = Forest.GetCurrentForest();
            foreach (GlobalCatalog gc in currentForest.GlobalCatalogs)
            {
                alGCs.Add(gc.Name);
            }
            return alGCs;
        }

        public List<string> EnumerateDomainControllers()
        {
            var alDcs = new List<string>();
            var domain = Domain.GetCurrentDomain();
            foreach (DomainController dc in domain.DomainControllers)
            {
                alDcs.Add(dc.Name);
            }
            return alDcs;
        }

        public void CreateTrust(string sourceForestName, string targetForestName)
        {
            var sourceForest = configService.GetForest(sourceForestName);

            var targetForest = configService.GetForest(targetForestName);

            // create an inbound forest trust

            sourceForest.CreateTrustRelationship(targetForest,
                TrustDirection.Outbound);
        }

        public void DeleteTrust(string sourceForestName, string targetForestName)
        {
            var sourceForest = configService.GetForest(sourceForestName);

            var targetForest = configService.GetForest(targetForestName);

            // delete forest trust

            sourceForest.DeleteTrustRelationship(targetForest);
        }

        public string GetCurrentDomainPath()
        {
            var de = configService.GetDirectoryEntry("LDAP://RootDSE");

            return "LDAP://" + de.Properties["defaultNamingContext"][0].ToString();
        }

        /// <summary>
        /// The parameter OuDn is the Organizational Unit distinguishedName such as OU=Users,dc=myDomain,dc=com
        /// </summary>
        /// <param name="OuDn"></param>
        /// <returns></returns>
        public List<string> EnumerateOU(string OuDn)
        {
            var alObjects = new List<string>();
            try
            {
                var directoryObject = configService.GetDirectoryEntry("LDAP://" + OuDn);
                foreach (DirectoryEntry child in directoryObject.Children)
                {
                    string childPath = child.Path.ToString();
                    alObjects.Add(childPath.Remove(0, 7));
                    //remove the LDAP prefix from the path

                    child.Close();
                    child.Dispose();
                }
                directoryObject.Close();
                directoryObject.Dispose();
            }
            catch (DirectoryServicesCOMException e)
            {
                Console.WriteLine("An Error Occurred: " + e.Message.ToString());
            }
            return alObjects;
        }

    }
}
