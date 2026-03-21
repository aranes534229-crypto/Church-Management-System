using System;

namespace ChurchMS1.Models
{
    public class AuditLogEntry
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string UserDisplayName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int? EntityId { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
