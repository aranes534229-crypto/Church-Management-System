using System;

namespace ChurchMS1.Models
{
    public class ClientFeedbackFollowUpItem
    {
        public int FeedbackId { get; set; }
        public int ClientId { get; set; }
        public int? BookingId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ServiceEventName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string FeedbackChannel { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
