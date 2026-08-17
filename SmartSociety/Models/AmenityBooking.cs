namespace SmartSociety.Models
{
    public class AmenityBooking
    {
        public int AmenityBookingId { get; set; }

        public int ResidentId { get; set; }

        public int AmenityId { get; set; }

        public DateTime BookingDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public string Status { get; set; } = "Confirmed";

        public Resident? Resident { get; set; }

        public Amenity? Amenity { get; set; }
    }
}