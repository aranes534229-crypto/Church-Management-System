using System;

namespace ChurchMS1.Models
{
    public class PasswordResetRequest
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;

        public DateTime RequestedAt { get; set; }
        public string Status { get; set; } = "Pending";

        public int? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}
