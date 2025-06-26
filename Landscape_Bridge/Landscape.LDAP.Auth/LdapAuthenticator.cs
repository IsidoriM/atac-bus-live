using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices.Protocols;
using System.Net;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Landscape.LDAP.Auth
{
    public class LdapUserInfo
    {
        public bool Authenticated { get; set; }
        public string UserName { get; set; }
        public string GivenName { get; set; }
        public string Surname { get; set; }
        public string EmailAddress { get; set; }
        public List<string> Groups { get; set; }
    }

    public class LdapAuthenticator
    {
        private readonly string _server = ConfigurationManager.AppSettings["LdapServer"];
        private readonly int _port = int.Parse(ConfigurationManager.AppSettings["LdapPort"]);
        private readonly bool _useSsl = bool.Parse(ConfigurationManager.AppSettings["UseSSL"]);
        private readonly string _baseDn = ConfigurationManager.AppSettings["BaseDn"];
        private readonly string _domain = ConfigurationManager.AppSettings["LdapDomain"];

        public IdentityUser AuthenticateByUsername(string username, string password)
        {
            IdentityUser user = null;
            string userDn = $"{_domain}\\{username}";

            try
            {
                var identifier = new LdapDirectoryIdentifier(_server, _port);
                using (var connection = new LdapConnection(identifier))
                {
                    connection.SessionOptions.ProtocolVersion = 3;
                    connection.AuthType = AuthType.Negotiate;

                    if (_useSsl)
                    {
                        connection.SessionOptions.SecureSocketLayer = true;
                    }

                    connection.Bind(new NetworkCredential(userDn, password));

                    var searchFilter = $"(sAMAccountName={username})";
                    var request = new SearchRequest(_baseDn, searchFilter, SearchScope.Subtree, null);
                    var response = (SearchResponse)connection.SendRequest(request);

                    if (response != null && response.Entries.Count >= 1)
                    {
                        var entry = response.Entries[0];
                        user = new IdentityUser
                        {
                            UserName = username,
                            Email = entry.Attributes["mail"]?[0]?.ToString()
                        };
                        // Se vuoi aggiungere altre proprietà custom, puoi farlo qui
                        return user;
                    }
                }
            }
            catch (LdapException)
            {
                // ...gestione errori...
            }

            return null;
        }

        public IdentityUser AuthenticateByEmail(string email, string password)
        {
            IdentityUser user = null;
            try
            {
                var identifier = new LdapDirectoryIdentifier(_server, _port);
                using (var connection = new LdapConnection(identifier))
                {
                    connection.SessionOptions.ProtocolVersion = 3;
                    connection.AuthType = AuthType.Negotiate;

                    if (_useSsl)
                    {
                        connection.SessionOptions.SecureSocketLayer = true;
                    }

                    // Cerca l'utente tramite email per ottenere lo username
                    var searchFilter = $"(mail={email})";
                    var request = new SearchRequest(_baseDn, searchFilter, SearchScope.Subtree, "sAMAccountName");
                    var response = (SearchResponse)connection.SendRequest(request);

                    if (response.Entries.Count == 1)
                    {
                        var entry = response.Entries[0];
                        var username = entry.Attributes["sAMAccountName"]?[0]?.ToString();
                        if (!string.IsNullOrEmpty(username))
                        {
                            user = AuthenticateByUsername(username, password);
                        }
                    }
                }
            }
            catch (LdapException)
            {
                // ...gestione errori...
            }

            return user;
        }
    }
}

