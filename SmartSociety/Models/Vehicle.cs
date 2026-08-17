namespace SmartSociety.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }

        public int ResidentId { get; set; }

        public string VehicleType { get; set; } = string.Empty;

        public string Make { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public string RegistrationNumber { get; set; } = string.Empty;

        public string? Color { get; set; }

        public Resident? Resident { get; set; }
    }
}