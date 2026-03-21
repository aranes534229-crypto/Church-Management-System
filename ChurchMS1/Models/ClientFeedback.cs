using System;

namespace ChurchMS1.Models
{
    public class ClientFeedback
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int? BookingId { get; set; }
        public int Rating { get; set; } = 5;
        public string Comment { get; set; } = string.Empty;
        public string FeedbackChannel { get; set; } = "In Person";
        public bool FollowUpNeeded { get; set; }
        public bool IsFollowUpResolved { get; set; }
        public int? ResolvedByUserId { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public int RecordedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
