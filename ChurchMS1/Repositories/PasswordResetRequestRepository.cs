using ChurchMS1.Models;
using ChurchMS1.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ChurchMS1.Repositories
{
    public class PasswordResetRequestRepository
    {
        public int CreateRequest(int userId)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            // Avoid multiple pending rows for same user (keep it clean)
            const string findSql = @"SELECT TOP 1 Id
                                     FROM PasswordResetRequests
                                     WHERE UserId=@uid AND Status='Pending'
                                     ORDER BY RequestedAt DESC";

            using (var find = new SqlCommand(findSql, conn))
            {
                find.Parameters.AddWithValue("@uid", userId);
                var existing = find.ExecuteScalar();
                if (existing != null && existing != DBNull.Value)
                {
                    int existingId = Convert.ToInt32(existing);

                    const string touchSql = @"UPDATE PasswordResetRequests
                                              SET RequestedAt = SYSUTCDATETIME()
                                              WHERE Id=@id";
                    using var touch = new SqlCommand(touchSql, conn);
                    touch.Parameters.AddWithValue("@id", existingId);
                    touch.ExecuteNonQuery();

                    AppLogger.Info($"Password reset request refreshed: requestId={existingId}, userId={userId}");
                    AuditTrail.Log("Request Reset", "Password Reset", existingId, $"Reset Request #{existingId}", $"Pending password reset request refreshed for user #{userId}.", userId);
                    return existingId;
                }
            }

            const string insertSql = @"INSERT INTO PasswordResetRequests (UserId)
                                      VALUES (@uid);
                                      SELECT SCOPE_IDENTITY();";

            using (var cmd = new SqlCommand(insertSql, conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                int id = Convert.ToInt32(cmd.ExecuteScalar());
                AppLogger.Info($"Password reset request created: requestId={id}, userId={userId}");
                AuditTrail.Log("Request Reset", "Password Reset", id, $"Reset Request #{id}", $"Password reset request created for user #{userId}.", userId);
                return id;
            }
        }

        public List<PasswordResetRequest> GetPending()
        {
            var list = new List<PasswordResetRequest>();

            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string sql = @"
                SELECT r.Id, r.UserId, r.RequestedAt, r.Status, r.ApprovedByUserId, r.ApprovedAt,
                       u.FullName, u.Username
                FROM PasswordResetRequests r
                INNER JOIN Users u ON u.Id = r.UserId
                WHERE r.Status='Pending'
                ORDER BY r.RequestedAt DESC;";

            using var cmd = new SqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new PasswordResetRequest
                {
                    Id = Convert.ToInt32(r["Id"]),
                    UserId = Convert.ToInt32(r["UserId"]),
                    FullName = r["FullName"]?.ToString() ?? string.Empty,
                    Username = r["Username"]?.ToString() ?? string.Empty,
                    RequestedAt = Convert.ToDateTime(r["RequestedAt"]),
                    Status = r["Status"]?.ToString() ?? "Pending",
                    ApprovedByUserId = r["ApprovedByUserId"] == DBNull.Value ? null : Convert.ToInt32(r["ApprovedByUserId"]),
                    ApprovedAt = r["ApprovedAt"] == DBNull.Value ? null : Convert.ToDateTime(r["ApprovedAt"])
                });
            }

            return list;
        }

        /// <summary>
        /// Approves a pending reset request and returns a generated temporary password.
        /// The staff user is forced to change it at next login.
        /// </summary>
        public string ApproveAndIssueTempPassword(int requestId, int adminUserId)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                // Load request -> userId
                const string getSql = @"SELECT UserId FROM PasswordResetRequests WHERE Id=@id AND Status='Pending'";
                int userId;

                using (var get = new SqlCommand(getSql, conn, tx))
                {
                    get.Parameters.AddWithValue("@id", requestId);
                    var obj = get.ExecuteScalar();
                    if (obj == null || obj == DBNull.Value)
                        throw new Exception("Request not found or already processed.");

                    userId = Convert.ToInt32(obj);
                }

                // Generate strong temporary password (admin gives it to staff)
                var tempPassword = PasswordHasher.GenerateStrongPassword();

                // Update user password + force change at next login
                const string userSql = @"UPDATE Users
                                         SET PasswordHash=@hash,
                                             MustChangePassword=1
                                         WHERE Id=@uid";
                using (var up = new SqlCommand(userSql, conn, tx))
                {
                    up.Parameters.AddWithValue("@uid", userId);
                    up.Parameters.AddWithValue("@hash", PasswordHasher.Hash(tempPassword));
                    up.ExecuteNonQuery();
                }

                // Mark request approved
                const string approveSql = @"UPDATE PasswordResetRequests
                                            SET Status='Approved',
                                                ApprovedByUserId=@admin,
                                                ApprovedAt=SYSUTCDATETIME()
                                            WHERE Id=@id";
                using (var ap = new SqlCommand(approveSql, conn, tx))
                {
                    ap.Parameters.AddWithValue("@id", requestId);
                    ap.Parameters.AddWithValue("@admin", adminUserId);
                    ap.ExecuteNonQuery();
                }

                tx.Commit();

                AppLogger.Warn($"Password reset APPROVED: requestId={requestId}, staffUserId={userId}, approvedBy={adminUserId}. Temporary password issued (shown to admin).");
                AuditTrail.Log("Approve Reset", "Password Reset", requestId, $"Reset Request #{requestId}", $"Temporary password issued for user #{userId}. User must change password at next login.", adminUserId);
                return tempPassword;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void Reject(int requestId, int adminUserId)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string sql = @"UPDATE PasswordResetRequests
                                 SET Status='Rejected',
                                     ApprovedByUserId=@admin,
                                     ApprovedAt=SYSUTCDATETIME()
                                 WHERE Id=@id AND Status='Pending'";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", requestId);
            cmd.Parameters.AddWithValue("@admin", adminUserId);

            if (cmd.ExecuteNonQuery() <= 0)
                throw new Exception("Request not found or already processed.");

            AppLogger.Info($"Password reset REJECTED: requestId={requestId}, adminUserId={adminUserId}");
            AuditTrail.Log("Reject Reset", "Password Reset", requestId, $"Reset Request #{requestId}", "Pending password reset request was rejected.", adminUserId);
        }
    }
}
