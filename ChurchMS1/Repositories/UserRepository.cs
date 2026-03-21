using ChurchMS1.Models;
using ChurchMS1.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ChurchMS1.Repositories
{
    public class UserRepository
    {
        public List<User> GetAll()
        {
            var users = new List<User>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string query = "SELECT Id, FullName, Username, Role, IsActive FROM Users";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"].ToString(),
                            Username = reader["Username"].ToString(),
                            Role = reader["Role"].ToString(),
                            Status = reader.GetBoolean(reader.GetOrdinal("IsActive")) ? "Active" : "Inactive"
                        });
                    }
                }
            }

            return users;
        }

        public User? GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string query = "SELECT Id, FullName, Username, Role, IsActive FROM Users WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;

                        return new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"].ToString(),
                            Username = reader["Username"].ToString(),
                            Role = reader["Role"].ToString(),
                            Status = reader.GetBoolean(reader.GetOrdinal("IsActive")) ? "Active" : "Inactive"
                        };
                    }
                }
            }
        }

        public User? Authenticate(string username, string password)
        {
            username = (username ?? string.Empty).Trim().ToLowerInvariant();
            password = password ?? string.Empty;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string query = @"SELECT Id, FullName, Username, Role, IsActive, PasswordHash, MustChangePassword
                                      FROM Users
                                      WHERE Username = @username";

                int id;
                string fullName;
                string uname;
                string role;
                bool isActive;
                bool mustChangePassword;
                string storedHash;

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;

                        id = Convert.ToInt32(reader["Id"]);
                        fullName = reader["FullName"].ToString() ?? string.Empty;
                        uname = reader["Username"].ToString() ?? string.Empty;
                        role = reader["Role"].ToString() ?? string.Empty;
                        isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                        storedHash = reader["PasswordHash"].ToString() ?? string.Empty;
                        mustChangePassword = reader.GetBoolean(reader.GetOrdinal("MustChangePassword"));
                    }
                }

                if (!isActive) return null;

                bool ok = PasswordHasher.Verify(password, storedHash);
                if (!ok) return null;

                // ✅ Seamless migration: if old DB had plaintext passwords, upgrade on successful login.
                if (!storedHash.StartsWith("PBKDF2$", StringComparison.Ordinal))
                {
                    try
                    {
                        UpgradePasswordHash(conn, id, password);
                        AppLogger.Info($"Upgraded password hash for userId={id} (username='{uname}')");
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error(ex, "Failed to upgrade password hash");
                        // Don't block login if upgrade fails.
                    }
                }

                return new User
                {
                    Id = id,
                    FullName = fullName,
                    Username = uname,
                    Role = role,
                    Status = "Active",
                    MustChangePassword = mustChangePassword
                };
            }
        }

        private static void UpgradePasswordHash(SqlConnection conn, int userId, string password)
        {
            const string sql = "UPDATE Users SET PasswordHash=@hash WHERE Id=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
            cmd.ExecuteNonQuery();
        }

        public bool UsernameExists(string username, int? excludeId = null)
        {
            username = (username ?? string.Empty).Trim();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE Username=@username";

                if (excludeId.HasValue)
                    query += " AND Id<>@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    if (excludeId.HasValue)
                        cmd.Parameters.AddWithValue("@id", excludeId.Value);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public User Add(User user)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string query = @"INSERT INTO Users (FullName, Username, PasswordHash, Role, IsActive)
                                       VALUES (@fullName, @username, @passwordHash, @role, @isActive);
                                       SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@fullName", user.FullName);
                    cmd.Parameters.AddWithValue("@username", user.Username);

                    // ✅ hash at rest (no plaintext passwords)
                    string hash = PasswordHasher.Hash(user.Password ?? string.Empty);
                    cmd.Parameters.AddWithValue("@passwordHash", hash);

                    cmd.Parameters.AddWithValue("@role", user.Role);
                    cmd.Parameters.AddWithValue("@isActive", user.Status == "Active");

                    user.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            AuditTrail.Log("Add", "User", user.Id, user.FullName ?? user.Username ?? $"User #{user.Id}", DescribeUser(user));
            return user;
        }

        public bool Delete(int id)
        {
            var before = GetById(id);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string query = "DELETE FROM Users WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Delete", "User", id, before?.FullName ?? before?.Username ?? $"User #{id}", DescribeUser(before));
                    return ok;
                }
            }
        }

        public bool Update(User user)
        {
            var before = GetById(user.Id);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string query = @"UPDATE Users
                                       SET FullName=@fullName,
                                           Username=@username,
                                           PasswordHash=@passwordHash,
                                           Role=@role,
                                           IsActive=@isActive
                                       WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", user.Id);
                    cmd.Parameters.AddWithValue("@fullName", user.FullName);
                    cmd.Parameters.AddWithValue("@username", user.Username);

                    // ✅ hash at rest (no plaintext passwords)
                    string hash = PasswordHasher.Hash(user.Password ?? string.Empty);
                    cmd.Parameters.AddWithValue("@passwordHash", hash);

                    cmd.Parameters.AddWithValue("@role", user.Role);
                    cmd.Parameters.AddWithValue("@isActive", user.Status == "Active");

                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Update", "User", user.Id, user.FullName ?? user.Username ?? $"User #{user.Id}", $"Before: {DescribeUser(before)}\nAfter: {DescribeUser(user)}");
                    return ok;
                }
            }
        }

        private static string DescribeUser(User? user)
        {
            if (user == null) return "No details";
            return $"Username: {user.Username}; Role: {user.Role}; Status: {user.Status}";
        }

        public List<User> Search(string keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();

            var users = new List<User>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string query = @"SELECT Id, FullName, Username, Role, IsActive
                                       FROM Users
                                       WHERE FullName LIKE @kw
                                          OR Username LIKE @kw
                                          OR Role LIKE @kw";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = reader["FullName"].ToString(),
                                Username = reader["Username"].ToString(),
                                Role = reader["Role"].ToString(),
                                Status = reader.GetBoolean(reader.GetOrdinal("IsActive")) ? "Active" : "Inactive"
                            });
                        }
                    }
                }
            }

            return users;
        }


        // =============================
        // SECURITY RECOVERY (Forgot Password)
        // =============================

        public bool HasRecoveryConfigured(int userId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = @"SELECT SecurityQuestion, SecurityAnswerHash FROM Users WHERE Id=@id";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);

                using var r = cmd.ExecuteReader();
                if (!r.Read()) return false;

                var q = r["SecurityQuestion"]?.ToString() ?? string.Empty;
                var a = r["SecurityAnswerHash"]?.ToString() ?? string.Empty;
                return !string.IsNullOrWhiteSpace(q) && !string.IsNullOrWhiteSpace(a);
            }
        }

        /// <summary>
        /// Returns role + recovery question/hash for a username.
        /// SecurityQuestion/SecurityAnswerHash can be empty if not configured.
        /// </summary>
        public (int UserId, string Role, bool IsActive, string SecurityQuestion, string SecurityAnswerHash)? GetRecoveryInfo(string username)
        {
            username = (username ?? string.Empty).Trim().ToLowerInvariant();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string sql = @"SELECT Id, Role, IsActive,
                                            ISNULL(SecurityQuestion,'') AS SecurityQuestion,
                                            ISNULL(SecurityAnswerHash,'') AS SecurityAnswerHash
                                     FROM Users
                                     WHERE Username=@u";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", username);

                using var r = cmd.ExecuteReader();
                if (!r.Read()) return null;

                return (
                    Convert.ToInt32(r["Id"]),
                    r["Role"]?.ToString() ?? string.Empty,
                    r.GetBoolean(r.GetOrdinal("IsActive")),
                    r["SecurityQuestion"]?.ToString() ?? string.Empty,
                    r["SecurityAnswerHash"]?.ToString() ?? string.Empty
                );
            }
        }

        public void SetRecoveryQuestion(int userId, string question, string answer)
        {
            question = (question ?? string.Empty).Trim();
            answer = NormalizeRecoveryAnswer(answer);

            if (string.IsNullOrWhiteSpace(question))
                throw new Exception("Security question is required.");

            if (string.IsNullOrWhiteSpace(answer))
                throw new Exception("Security answer is required.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string sql = @"UPDATE Users
                                     SET SecurityQuestion=@q,
                                         SecurityAnswerHash=@a
                                     WHERE Id=@id";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.Parameters.AddWithValue("@q", question);
                cmd.Parameters.AddWithValue("@a", PasswordHasher.Hash(answer));

                cmd.ExecuteNonQuery();
            }

            AuditTrail.Log("Set Recovery Question", "Security", userId, $"User #{userId}", "Security recovery question was configured or updated.");
        }

        public bool VerifyRecoveryAnswer(int userId, string answer)
        {
            answer = NormalizeRecoveryAnswer(answer);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string sql = @"SELECT ISNULL(SecurityAnswerHash,'') FROM Users WHERE Id=@id";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);

                var stored = cmd.ExecuteScalar()?.ToString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(stored)) return false;

                return PasswordHasher.Verify(answer, stored);
            }
        }

        public void ResetPassword(int userId, string newPassword, bool mustChangePassword)
        {
            newPassword = (newPassword ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(newPassword))
                throw new Exception("Password is required.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = @"UPDATE Users
                                     SET PasswordHash=@hash,
                                         MustChangePassword=@mustChange
                                     WHERE Id=@id";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.Parameters.AddWithValue("@hash", PasswordHasher.Hash(newPassword));
                cmd.Parameters.AddWithValue("@mustChange", mustChangePassword);

                cmd.ExecuteNonQuery();
            }

            AuditTrail.Log("Reset Password", "Security", userId, $"User #{userId}", mustChangePassword ? "Password reset completed. User must change password at next login." : "Password reset completed.");
        }

        private static string NormalizeRecoveryAnswer(string answer)
        {
            // User-friendly: ignore leading/trailing spaces + case
            return (answer ?? string.Empty).Trim().ToLowerInvariant();
        }

    }
}
