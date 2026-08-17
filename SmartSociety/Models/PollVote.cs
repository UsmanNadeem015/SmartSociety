namespace SmartSociety.Models
{
    public class PollVote
    {
        public int PollVoteId { get; set; }

        public int PollId { get; set; }

        public int ResidentId { get; set; }

        public string SelectedOption { get; set; } = string.Empty;

        public DateTime VotedAt { get; set; } = DateTime.Now;

        public Poll? Poll { get; set; }

        public Resident? Resident { get; set; }
    }
}