using System.Collections.Generic;
using adproject.Models;

namespace adproject.Services
{
    public class PunchService
    {
        // A single global list for storing punch records for the entire application lifetime
        private readonly List<PunchRecord> _records = new();

        // Convenience property returns total number of punch records
        // Useful for debugging or showing record count in UI
        public int TotalCount => _records.Count;

        public void PunchIn(string userName)
        {
            // Records an "IN" (check-in) punch
            AddRecord(userName, true);
        }

        public void PunchOut(string userName)
        {
            // Records an "OUT" (check-out) punch
            AddRecord(userName, false);
        }

        private void AddRecord(string userName, bool isIn)
        {
            // If userName is empty or whitespace — store as "UNKNOWN"
            // So that records still get created for debugging
            var name = string.IsNullOrWhiteSpace(userName)
                ? "UNKNOWN"
                : userName.Trim();

            var rec = new PunchRecord
            {
                UserName = name,         // Person that punched
                Time = DateTime.Now,     // Timestamp
                IsCheckIn = isIn         // true = IN, false = OUT
            };

            _records.Add(rec);   // Add the punch entry to our in-memory list

            // Debug log output — can be seen at the bottom VS Output console
            Console.WriteLine($"[PunchService] Added record: {name}, {(isIn ? "IN" : "OUT")}, total = {_records.Count}");
        }

        public List<PunchRecord> GetAll()
        {
            // IMPORTANT:
            // We return the actual list — NOT a copy.
            // This allows UI to see live changes in real time.
            return _records;
        }
    }
}
