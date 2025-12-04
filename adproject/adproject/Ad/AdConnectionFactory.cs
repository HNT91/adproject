using System.Net;
using System.DirectoryServices.Protocols;
namespace adproject.Ad
{
    public class AdConnectionFactory
    {
        public static LdapConnection Connect()
        {
            var credential = new NetworkCredential(
                $"{AdConfig.Username}@{AdConfig.Domain}",
                AdConfig.Password);

            var connection = new LdapConnection(AdConfig.Server)
            {
                Credential = credential,
                AuthType = AuthType.Negotiate
            };

            connection.Bind();
            return connection;
        }
    }
}

