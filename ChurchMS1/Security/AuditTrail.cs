using ChurchMS1.Models;
using ChurchMS1.Repositories;
using System;

namespace ChurchMS1.Security
{
    public static class AuditTrail
    {
        public static void Log(string action, string entityType, int? entityId, string entityName, string details, int? userId = null, string? userDisplayName = null)
        {
            try
            {
                var current = AppSession.CurrentUser;
                AppData.AuditLogsRepo.Add(new AuditLogEntry
                {
                    UserId = userId ?? current?.Id,
                    UserDisplayName = !string.IsNullOrWhiteSpace(userDisplayName)
                        ? userDisplayName!.Trim()
                        : (current?.FullName ?? current?.Username ?? "System"),
                    Action = action ?? string.Empty,
                    EntityType = entityType ?? string.Empty,
                    EntityId = entityId,
                    EntityName = entityName ?? string.Empty,
                    Details = details ?? string.Empty,
                    CreatedAt = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex, "Failed to write audit log entry");
            }
        }
    }
}
