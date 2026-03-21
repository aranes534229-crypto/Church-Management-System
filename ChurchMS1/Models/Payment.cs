using System;

namespace ChurchMS1.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ServiceEventId { get; set; }
        public int? BookingId { get; set; } // optional link to a scheduled service/event
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.Now;

        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsVerified { get; set; } = false;
        public int? VerifiedByUserId { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }
}
