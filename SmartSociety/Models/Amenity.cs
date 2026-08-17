namespace SmartSociety.Models
{
    public class Amenity
    {
        public int AmenityId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ICollection<AmenityBooking> Bookings { get; set; } = new List<AmenityBooking>();
    }
}