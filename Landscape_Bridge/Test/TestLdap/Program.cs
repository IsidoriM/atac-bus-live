using Landscape.LDAP.Auth;
using System;

namespace TestLdap
{
    internal class Program
    {
        private const string _server = "ldap-awseuc1.enelint.global";
        private const int _port = 389;
        private const bool _useSsl = false;
        private const string _baseDn = "OU=enel,DC=enelint,DC=global";

        static void Main(string[] args)
        {
            Console.WriteLine("This is a test program for LDAP authentication.");

            try
            {
                string _domain = "enelint.global";

                Console.Write("Enter your username: ");
                var username = Console.ReadLine()?.Trim() ?? string.Empty;
                Console.Write("Enter your password: ");
                var password = Console.ReadLine()?.Trim() ?? string.Empty;

                if (username.Contains("\\") || username.Contains("/"))
                {
                    _domain = username.Split(new[] { '\\', '/' }, 2)[0].Trim();
                    username = username.Split(new[] { '\\', '/' }, 2)[1].Trim();
                }

                var authenticator = new LdapAuthenticator(_server, _port, _useSsl, _baseDn, _domain);

                var userInfo = authenticator.AuthenticateByUsername(username, password);
                Console.WriteLine($"Authenticated: {userInfo.Authenticated}, UserName: {userInfo.UserName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred during authentication:");
                Console.Write(ex.Message);
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
            }

            Console.ReadLine();
        }
    }
}
