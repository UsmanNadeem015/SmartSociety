namespace SmartSociety.Models
{
    public class Resident
    {
        public int ResidentId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int? FlatId { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public string EmergencyContact { get; set; } = string.Empty;

        public string ResidentType { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public Flat? Flat { get; set; }

        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();

        public ICollection<AmenityBooking> AmenityBookings { get; set; } = new List<AmenityBooking>();
    }
}