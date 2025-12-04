using System.Collections.Generic;

namespace adproject.Models
{
    public class AdGroup
    {
        public string Name { get; set; } = string.Empty;
        public string SamAccountName { get; set; } = string.Empty;
        public List<string> Members { get; set; } = new();
    }
}
