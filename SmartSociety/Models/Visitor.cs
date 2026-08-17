namespace SmartSociety.Models
{
    public class Visitor
    {
        public int VisitorId { get; set; }

        public int FlatId { get; set; }

        public string VisitorName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string VehicleNumber { get; set; } = string.Empty;

        public string GatePassCode { get; set; } = string.Empty;

        public DateTime ValidFrom { get; set; }

        public DateTime ValidUntil { get; set; }

        public bool IsUsed { get; set; }

        public Flat? Flat { get; set; }

        public ICollection<GateLog> GateLogs { get; set; } = new List<GateLog>();
    }
}