using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices.Protocols;
using System.Net;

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

        public LdapAuthenticator()
        {
        }

        public LdapAuthenticator(string server, int port, bool useSsl, string baseDn, string domain)
        {
            _server = server;
            _port = port;
            _useSsl = useSsl;
            _baseDn = baseDn;
            _domain = domain;
        }

        public LdapUserInfo AuthenticateByUsername(string username, string password)
        {
            LdapUserInfo user = null;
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
                        user = new LdapUserInfo
                        {
                            Authenticated = true,
                            UserName = username,
                            GivenName = entry.Attributes["givenName"]?[0]?.ToString(),
                            Surname = entry.Attributes["sn"]?[0]?.ToString(),
                            EmailAddress = entry.Attributes["mail"]?[0]?.ToString(),
                            Groups = new List<string>()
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

        public LdapUserInfo AuthenticateByEmail(string email, string password)
        {
            LdapUserInfo user = null;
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

