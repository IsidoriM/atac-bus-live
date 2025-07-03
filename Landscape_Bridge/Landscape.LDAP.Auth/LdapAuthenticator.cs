using Microsoft.AspNetCore.Identity;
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
        private readonly string _sserver = ConfigurationManager.AppSettings["SLdapServer"];
        private readonly int _port = int.Parse(ConfigurationManager.AppSettings["LdapPort"]);
        private readonly int _sport = int.Parse(ConfigurationManager.AppSettings["SLdapPort"]);
        private readonly bool _useSsl = bool.Parse(ConfigurationManager.AppSettings["UseSSL"]);
        private readonly string _baseDn = ConfigurationManager.AppSettings["BaseDn"];
        private readonly string _domain = ConfigurationManager.AppSettings["LdapDomain"];

        public LdapUserInfo AuthenticateByUsername(string username, string password)
        {
            LdapUserInfo user = null;
            string server = _server;
            int port = _port;
            try
            {
                if (_useSsl)
                {
                    server = _sserver;
                    port = _sport;
                }

                // Specify AD server and port
                var identifier = new LdapDirectoryIdentifier(server, port);
                using (var connection = new LdapConnection(identifier))
                {
                    connection.SessionOptions.ProtocolVersion = 3;
                    connection.AuthType = AuthType.Negotiate;

                    if (_useSsl)
                    {
                        connection.SessionOptions.SecureSocketLayer = true;
                    }

                    // Bind with user-provided creds and specified domain
                    connection.Bind(new NetworkCredential(username, password, _domain));

                    // Search using node path instead of _baseDn
                    var nodePath = $"LDAP://{server}/{_baseDn}";
                    var searchFilter = $"(sAMAccountName={username})";
                    var request = new SearchRequest(nodePath, searchFilter, SearchScope.Subtree, null);

                    var response = (SearchResponse)connection.SendRequest(request);
                    if (response != null && response.Entries.Count >= 1)
                    {
                        var entry = response.Entries[0];
                        user = new LdapUserInfo
                        {
                            UserName = username,
                            EmailAddress = entry.Attributes["mail"]?[0]?.ToString()
                        };
                        return user;
                    }
                }
            }
            catch (LdapException)
            {
                // optional logging
            }
            return null;
        }

        public LdapUserInfo AuthenticateByEmail(string email, string password)
        {
            LdapUserInfo user = null;
            try
            {
                // Adjust the connection similarly
                var identifier = new LdapDirectoryIdentifier("ldap-awseuc1.enelint.global", _port);
                using (var connection = new LdapConnection(identifier))
                {
                    connection.SessionOptions.ProtocolVersion = 3;
                    connection.AuthType = AuthType.Negotiate;

                    if (_useSsl)
                    {
                        connection.SessionOptions.SecureSocketLayer = true;
                    }

                    // We'll do a quick search by mail, then authenticate by username
                    var searchFilter = $"(mail={email})";
                    // Removed _baseDn, replaced with the node path
                    var nodePath = "LDAP://ldap-awseuc1.enelint.global/OU=enel,DC=enelint,DC=global";
                    var request = new SearchRequest(nodePath, searchFilter, SearchScope.Subtree, "sAMAccountName");
                    var response = (SearchResponse)connection.SendRequest(request);

                    if (response.Entries.Count == 1)
                    {
                        var entry = response.Entries[0];
                        var foundUser = entry.Attributes["sAMAccountName"]?[0]?.ToString();
                        if (!string.IsNullOrEmpty(foundUser))
                        {
                            // We now bind with found username
                            return AuthenticateByUsername(foundUser, password);
                        }
                    }
                }
            }
            catch (LdapException)
            {
                // optional logging
            }
            return user;
        }
    }
}

