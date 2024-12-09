using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Landscape.ActiveDirectory.Lib.Services
{
    public class ActiveDirectoryConfigService
    {
        // usando WinNT:// al posto di LDAP:// si può lavorare a livello di local machine
        // come aggiungere un utente

        //public string GetDomain() => "lucamorelli.local";
        //public string GetNode() => $"LDAP://lucamorelli.local/CN=Users,DC=lucamorelli,DC=local";
        private string Domain { get; }
        private string Node { get; }
        private string UserName { get; }
        private string Password { get; }
        private bool Impersonate { get; }

        public ActiveDirectoryConfigService(string domain, string node, string userName, string password,
            bool impersonale)
        {
            UserName = userName;
            Password = password;
            Impersonate = Impersonate;
            Node = node;
            Domain = domain;
        }

        public ActiveDirectoryConfigService()
        {
            Impersonate = false;
            //UserName = "luca";
            //Password = "61Controller!";
            UserName = "administrator";
            Password = "Segreta2014";
            Node = $"LDAP://172.18.0.52/CN=Users,DC=herasviluppo,DC=local";
            Domain = "172.18.0.52";
        }

        public DirectorySearcher GetSearcher()
        {
            //            var entry = new DirectoryEntry(GetNode());
            var entry = GetDirectoryEntry(Node);
            var search = new DirectorySearcher(entry);
            return search;
        }

        public DirectoryEntry GetDirectoryEntry(string ouPath)
        {
            if (Impersonate)
            {
                return new DirectoryEntry(ouPath); //connect to server
            }
            else
            {
                return new DirectoryEntry(ouPath,
                    UserName, Password); //connect to server
            }
        }

        //public PrincipalContext GetDomainPrincipalContext() {
        //    if (Impersonate)
        //    {
        //        return new PrincipalContext(ContextType.Domain,
        //            GetDomain());
        //    }
        //    else
        //    {
        //        var pc = new PrincipalContext(ContextType.Domain,
        //            GetDomain(), UserName, Password);
        //        // questo è necessario, perché se le credenziali sono sbagliate e fallisce
        //        // l'autenticazione, alla lettura genera eccezi0one
        //        var conn = pc.ConnectedServer;

        //        return pc; 
        //    }
        //}

        private PrincipalContext GetPrincipalContext(ContextType contextType, string name)
        {
            if (Impersonate)
            {
                return new PrincipalContext(contextType,
                    name);
            }
            else
            {
                var pc = new PrincipalContext(contextType,
                    name, UserName, Password);
                // questo è necessario, perché se le credenziali sono sbagliate e fallisce
                // l'autenticazione, alla lettura genera eccezi0one
                var conn = pc.ConnectedServer;

                return pc;
            }
        }
        private DirectoryContext GetDirectoryContext(DirectoryContextType contextType, string name)
        {
            if (Impersonate)
            {
                return new DirectoryContext(contextType,
                    name);
            }
            else
            {
                var pc = new DirectoryContext(contextType,
                    name, UserName, Password);
                // questo è necessario, perché se le credenziali sono sbagliate e fallisce
                // l'autenticazione, alla lettura genera eccezi0one
                //var conn = pc.ConnectedServer;

                return pc;
            }
        }
        public PrincipalContext GetDomainPrincipalContext() => GetPrincipalContext(ContextType.Domain, this.Domain);
        public PrincipalContext GetDomainNodePrincipalContext() => GetNodePrincipalContext(ContextType.Domain, this.Domain);

        public DirectoryContext GetDomainDirectoryContext(string name) => GetDirectoryContext(DirectoryContextType.Domain, name);
        public DirectoryContext GetDomainDirectoryContext() => GetDirectoryContext(DirectoryContextType.Domain, this.Domain);


        public Forest GetForest(string forestName)
        {
            return Forest.GetForest(GetDirectoryContext(
                            DirectoryContextType.Forest, forestName));
        }
        public void DirectoryEntryConfigurationSettings(string domainADsPath)
        {
            // Bind to current domain

            DirectoryEntry entry = new DirectoryEntry(domainADsPath);
            DirectoryEntryConfiguration entryConfiguration = entry.Options;

            Console.WriteLine("Server: " + entryConfiguration.GetCurrentServerName());
            Console.WriteLine("Page Size: " + entryConfiguration.PageSize.ToString());
            Console.WriteLine("Password Encoding: " +
                entryConfiguration.PasswordEncoding.ToString());
            Console.WriteLine("Password Port: " +
                entryConfiguration.PasswordPort.ToString());
            Console.WriteLine("Referral: " + entryConfiguration.Referral.ToString());
            Console.WriteLine("Security Masks: " +
                entryConfiguration.SecurityMasks.ToString());
            Console.WriteLine("Is Mutually Authenticated: " +
                entryConfiguration.IsMutuallyAuthenticated().ToString());
            Console.WriteLine();
            Console.ReadLine();
        }

        private PrincipalContext GetNodePrincipalContext(ContextType contextType, string name)
        {
            var node = this.Node.Substring(this.Node.LastIndexOf("/") + 1);
            if (Impersonate)
            {
                return new PrincipalContext(contextType,
                    name, node);
            }
            else
            {
                var pc = new PrincipalContext(contextType,
                    name, node, UserName, Password);
                // questo è necessario, perché se le credenziali sono sbagliate e fallisce
                // l'autenticazione, alla lettura genera eccezi0one
                var conn = pc.ConnectedServer;

                return pc;
            }
        }

    }
}