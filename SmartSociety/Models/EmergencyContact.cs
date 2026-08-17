namespace SmartSociety.Models
{
    public class EmergencyContact
    {
        public int EmergencyContactId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}