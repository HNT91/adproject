using System.Collections.Generic;
using System.DirectoryServices.Protocols;
using adproject.Ad;
using adproject.Models;

namespace adproject.Services
{
    public class AdUserService
    {
        // Main function that retrieves all Active Directory user accounts
        public List<AdUser> GetAllUsers()
        {
            var users = new List<AdUser>();
            // List to store all users we collect from AD

            using var connection = AdConnectionFactory.Connect();
            // Open LDAP connection using our AD connection factory

            var searchRequest = new SearchRequest(
                AdConfig.BaseDn,                                   // Base DN (starting point in AD tree)
                "(&(objectClass=user)(!(objectClass=computer)))",  // LDAP filter: get only users, not computer accounts
                SearchScope.Subtree,                               // Search the entire tree below BaseDn
                new[] { "sAMAccountName", "displayName", "mail" }); // AD attributes we want to retrieve

            var response = (SearchResponse)connection.SendRequest(searchRequest);
            // Send LDAP request and receive a response containing found entries

            foreach (SearchResultEntry entry in response.Entries)
            {
                // Helper function to safely extract attribute values from AD
                string GetAttr(string name)
                {
                    if (!entry.Attributes.Contains(name))
                        return string.Empty;  // If attribute doesn't exist return empty

                    var attr = entry.Attributes[name];
                    if (attr == null || attr.Count == 0)
                        return string.Empty;  // If attribute exists but has no values

                    return attr[0]?.ToString() ?? string.Empty; // Return first attribute value as string
                }

                // Create user model object from AD attributes
                var user = new AdUser
                {
                    SamAccountName = GetAttr("sAMAccountName"),  // Example: "kpetrova"
                    DisplayName = GetAttr("displayName"),     // Example: "Kate Petrova"
                    Email = GetAttr("mail")             // Example: "kate.petrova@company.com"
                };

                users.Add(user);  // Store user in the list
            }

            return users ?? new List<AdUser>();
            // Return collected users or an empty list if somehow null
        }
    }
}
