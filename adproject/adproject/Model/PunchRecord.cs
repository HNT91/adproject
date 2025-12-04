namespace adproject.Models
{
    public class PunchRecord
    {
        public string UserName { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public bool IsCheckIn { get; set; } // true = IND, false = UD
    }
}
