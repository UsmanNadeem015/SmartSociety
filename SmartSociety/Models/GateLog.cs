namespace SmartSociety.Models
{
    public class GateLog
    {
        public int GateLogId { get; set; }

        public int VisitorId { get; set; }

        public string GuardId { get; set; } = string.Empty;

        public DateTime EntryTime { get; set; }

        public DateTime? ExitTime { get; set; }

        public string Status { get; set; } = string.Empty;

        public Visitor? Visitor { get; set; }

        public ApplicationUser? Guard { get; set; }
    }
}