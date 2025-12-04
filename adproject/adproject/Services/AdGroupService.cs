using System;
using System.Collections.Generic;
using System.DirectoryServices.Protocols;
using System.Text;
using adproject.Ad;
using adproject.Models;

namespace adproject.Services
{
    public class AdGroupService
    {
        public List<AdGroup> GetAllGroups()
        {
            var groups = new List<AdGroup>();  // Create list to store AD groups

            try
            {
                using var connection = AdConnectionFactory.Connect();
                // Establish an LDAP connection to Active Directory

                var searchRequest = new SearchRequest(
                    AdConfig.BaseDn,           // Base DN (root of search)
                    "(&(objectClass=group))",  // LDAP filter load only AD groups
                    SearchScope.Subtree,       // Search entire directory tree
                    new[] { "cn", "sAMAccountName", "member" });
                // Attributes we want to retrieve

                var response = (SearchResponse)connection.SendRequest(searchRequest);
                // Send LDAP query and receive results

                foreach (SearchResultEntry entry in response.Entries)
                {
                    // Helper method to safely extract attribute values
                    string Attr(string name)
                    {
                        return entry.Attributes.Contains(name) &&
                               entry.Attributes[name].Count > 0
                            ? entry.Attributes[name][0]?.ToString() ?? string.Empty
                            : string.Empty;
                    }

                    // Create AdGroup model and populate properties
                    var group = new AdGroup
                    {
                        Name = Attr("cn"),                    // Group common name
                        SamAccountName = Attr("sAMAccountName")  // Group ID / login name
                    };

                    // Check if the group has members
                    if (entry.Attributes.Contains("member"))
                    {
                        foreach (var m in entry.Attributes["member"])
                        {
                            if (m == null)
                                continue;

                            // m может быть string или byte[]
                            string memberValue = m switch
                            {
                                string s => s,
                                byte[] bytes => Encoding.UTF8.GetString(bytes),
                                _ => m.ToString() ?? string.Empty
                            };

                            if (!string.IsNullOrWhiteSpace(memberValue))
                            {
                                group.Members.Add(memberValue);
                                // Сохраняем нормальную строку DN, а не "System.Byte[]"
                            }
                        }
                    }

                    groups.Add(group);  // Add group to the final collection
                }
            }
            catch (LdapException ex)  // If connection to AD fails
            {
                Console.WriteLine("ERROR: LDAP server unavailable  " + ex.Message);
                Console.WriteLine("OK — returning empty group list.");
                // Instead of crashing, we return an empty list and UI keeps working
            }
            catch (Exception ex)  // Any other unexpected error
            {
                Console.WriteLine("Unexpected error in GetAllGroups(): " + ex.Message);
            }

            return groups;  // Return final list (may be empty)
        }
    }
}
