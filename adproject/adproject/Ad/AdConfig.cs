using System;
namespace adproject.Ad
{
    public static class AdConfig
    {
        public static string Server = "10.42.2.230";           // IP or name on AD server
        public static string Domain = "wiseguysdomain.local";     // domain name
        public static string Username = "Administrator";      // AD-user
        public static string Password = "Simple1!";           // pass
        public static string BaseDn = "DC=wiseguysdomain,DC=local"; // base DN
    }
}

