using ChurchMS1.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ChurchMS1.Repositories
{
    public class AuditLogRepository
    {
        public AuditLogEntry Add(AuditLogEntry entry)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string sql = @"INSERT INTO dbo.AuditLogs
                                (UserId, UserDisplayName, Action, EntityType, EntityId, EntityName, Details, CreatedAt)
                                VALUES
                                (@userId, @userDisplayName, @action, @entityType, @entityId, @entityName, @details, @createdAt);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", (object?)entry.UserId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@userDisplayName", string.IsNullOrWhiteSpace(entry.UserDisplayName) ? "System" : entry.UserDisplayName.Trim());
            cmd.Parameters.AddWithValue("@action", entry.Action ?? string.Empty);
            cmd.Parameters.AddWithValue("@entityType", entry.EntityType ?? string.Empty);
            cmd.Parameters.AddWithValue("@entityId", (object?)entry.EntityId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@entityName", entry.EntityName ?? string.Empty);
            cmd.Parameters.AddWithValue("@details", entry.Details ?? string.Empty);
            cmd.Parameters.AddWithValue("@createdAt", entry.CreatedAt == default ? DateTime.Now : entry.CreatedAt);

            entry.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return entry;
        }

        public List<AuditLogEntry> GetRecent(int limit = 400, string? keyword = null, string? action = null, string? entityType = null, DateTime? startAt = null, DateTime? endAt = null)
        {
            var list = new List<AuditLogEntry>();
            keyword = (keyword ?? string.Empty).Trim();
            action = (action ?? string.Empty).Trim();
            entityType = (entityType ?? string.Empty).Trim();
            DateTime? startFilter = startAt?.Date;
            DateTime? endFilter = endAt;

            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string sql = @"SELECT TOP (@limit)
                                        a.Id,
                                        a.UserId,
                                        CASE
                                            WHEN NULLIF(LTRIM(RTRIM(a.UserDisplayName)), '') IS NOT NULL THEN a.UserDisplayName
                                            WHEN u.Id IS NOT NULL THEN ISNULL(u.FullName, u.Username)
                                            ELSE 'System'
                                        END AS UserDisplayName,
                                        a.Action,
                                        a.EntityType,
                                        a.EntityId,
                                        a.EntityName,
                                        a.Details,
                                        a.CreatedAt
                                 FROM dbo.AuditLogs a
                                 LEFT JOIN dbo.Users u ON u.Id = a.UserId
                                 WHERE (@action = '' OR a.Action = @action)
                                   AND (@entityType = '' OR a.EntityType = @entityType)
                                   AND (@startAt IS NULL OR a.CreatedAt >= @startAt)
                                   AND (@endAt IS NULL OR a.CreatedAt < @endAt)
                                   AND (
                                        @keyword = ''
                                        OR a.UserDisplayName LIKE @keywordLike
                                        OR a.Action LIKE @keywordLike
                                        OR a.EntityType LIKE @keywordLike
                                        OR a.EntityName LIKE @keywordLike
                                        OR a.Details LIKE @keywordLike
                                       )
                                 ORDER BY a.CreatedAt DESC, a.Id DESC;";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@limit", Math.Max(50, limit));
            cmd.Parameters.AddWithValue("@action", action);
            cmd.Parameters.AddWithValue("@entityType", entityType);
            cmd.Parameters.AddWithValue("@keyword", keyword);
            cmd.Parameters.AddWithValue("@keywordLike", "%" + keyword + "%");
            cmd.Parameters.AddWithValue("@startAt", (object?)startFilter ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@endAt", (object?)endFilter ?? DBNull.Value);

            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));

            return list;
        }

        private static AuditLogEntry Map(SqlDataReader r)
        {
            return new AuditLogEntry
            {
                Id = Convert.ToInt32(r["Id"]),
                UserId = r["UserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["UserId"]),
                UserDisplayName = r["UserDisplayName"]?.ToString() ?? "System",
                Action = r["Action"]?.ToString() ?? string.Empty,
                EntityType = r["EntityType"]?.ToString() ?? string.Empty,
                EntityId = r["EntityId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["EntityId"]),
                EntityName = r["EntityName"]?.ToString() ?? string.Empty,
                Details = r["Details"]?.ToString() ?? string.Empty,
                CreatedAt = r["CreatedAt"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
