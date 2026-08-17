namespace SmartSociety.Models
{
    public class Complaint
    {
        public int ComplaintId { get; set; }

        public int ResidentId { get; set; }

        public string Category { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public string? PhotoPath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? AssignedStaffId { get; set; }

        public Resident? Resident { get; set; }
    }
}