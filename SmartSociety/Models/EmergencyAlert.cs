namespace SmartSociety.Models
{
    public class EmergencyAlert
    {
        public int EmergencyAlertId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
    }
}