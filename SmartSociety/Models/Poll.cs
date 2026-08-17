namespace SmartSociety.Models
{
    public class Poll
    {
        public int PollId { get; set; }

        public string Question { get; set; } = string.Empty;

        public string Options { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
    }
}