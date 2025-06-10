using System;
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
        private string _server = ConfigurationManager.AppSettings["LdapServer"];
        private int _port = int.Parse(ConfigurationManager.AppSettings["LdapPort"]);
        private readonly bool _useSsl = bool.Parse(ConfigurationManager.AppSettings["UseSSL"]);
        private readonly string _baseDn = ConfigurationManager.AppSettings["BaseDn"];
        private readonly string _domain = ConfigurationManager.AppSettings["LdapDomain"];

        public LdapUserInfo AuthenticateByUsername(string username, string password)
        {
            var userInfo = new LdapUserInfo
            {
                Authenticated = false,
                UserName = username,
                Groups = new List<string>()
            };

            string userDn = $"{_domain}\\{username}";

            if (_useSsl)
            {
                _port = int.Parse(ConfigurationManager.AppSettings["SLdapPort"]);
                _server = ConfigurationManager.AppSettings["SLdapServer"];
            }

            var identifier = new LdapDirectoryIdentifier(_server, _port, false, false);
            using (var connection = new LdapConnection(identifier))
            {
                try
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
                        userInfo.GivenName = entry.Attributes["givenName"]?[0]?.ToString();
                        userInfo.Surname = entry.Attributes["sn"]?[0]?.ToString();
                        userInfo.EmailAddress = entry.Attributes["mail"]?[0]?.ToString();

                        var attr = entry.Attributes["memberOf"];
                        if (attr != null)
                        {
                            foreach (var item in attr)
                            {
                                userInfo.Groups.Add(item.ToString());
                            }
                        }

                        userInfo.Authenticated = true;
                    }

                }
                catch (LdapException ex)
                {
                    userInfo.Authenticated = false;
                }
                catch (Exception ex)
                {
                    userInfo.Authenticated = false;
                }

                return userInfo;
            }

        }

        public LdapUserInfo AuthenticateByEmail(string email, string password)
        {
            var userInfo = new LdapUserInfo
            {
                Authenticated = false,
                Groups = new List<string>()
            };

            try
            {
                // Configurazione LDAP
                string server = ConfigurationManager.AppSettings["LdapServer"];
                int port = int.Parse(ConfigurationManager.AppSettings["LdapPort"]);
                bool useSsl = bool.Parse(ConfigurationManager.AppSettings["UseSSL"]);
                string baseDn = ConfigurationManager.AppSettings["BaseDn"];
                string domain = ConfigurationManager.AppSettings["LdapDomain"];

                if (useSsl)
                {
                    port = int.Parse(ConfigurationManager.AppSettings["SLdapPort"]);
                    server = ConfigurationManager.AppSettings["SLdapServer"];
                }

                var identifier = new LdapDirectoryIdentifier(server, port);

                // 1. Cerca l'utente tramite email (bind anonimo o con utente di servizio)
                using (var searchConnection = new LdapConnection(identifier))
                {
                    searchConnection.SessionOptions.ProtocolVersion = 3;
                    searchConnection.AuthType = AuthType.Negotiate;
                    if (useSsl)
                        searchConnection.SessionOptions.SecureSocketLayer = true;

                    var searchFilter = $"(mail={email})";
                    var request = new SearchRequest(baseDn, searchFilter, SearchScope.Subtree, "sAMAccountName");
                    var response = (SearchResponse)searchConnection.SendRequest(request);

                    if (response.Entries.Count == 1)
                    {
                        var entry = response.Entries[0];
                        var username = entry.Attributes["sAMAccountName"]?[0]?.ToString();
                        if (!string.IsNullOrEmpty(username))
                        {
                            // 2. Verifica credenziali utente con nuovo bind
                            string userDn = $"{domain}\\{username}";
                            using (var userConnection = new LdapConnection(identifier))
                            {
                                userConnection.SessionOptions.ProtocolVersion = 3;
                                userConnection.AuthType = AuthType.Basic;
                                if (useSsl)
                                    userConnection.SessionOptions.SecureSocketLayer = true;

                                try
                                {
                                    userConnection.Bind(new NetworkCredential(userDn, password));
                                    // Se il bind ha successo, recupera le info complete
                                    userInfo = AuthenticateByUsername(username, password);
                                }
                                catch (LdapException)
                                {
                                    userInfo.Authenticated = false;
                                }
                            }
                        }
                    }
                }
            }
            catch (LdapException)
            {
                userInfo.Authenticated = false;
            }
            catch (Exception)
            {
                userInfo.Authenticated = false;
            }

            return userInfo;
        }
    }
}