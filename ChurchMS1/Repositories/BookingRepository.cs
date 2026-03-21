using ChurchMS1.Models;
using ChurchMS1.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ChurchMS1.Repositories
{
    public class BookingRepository
    {
        public List<Booking> GetAll()
        {
            var list = new List<Booking>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, ClientId, ServiceEventId, ScheduledDate, Notes,
                                        CreatedByUserId, AssignedToUserId, CreatedAt,
                                        IsCompleted, CompletedAt, CompletedByUserId
                                 FROM Bookings
                                 ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(Map(r));
                }
            }

            return list;
        }

        public Booking? GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, ClientId, ServiceEventId, ScheduledDate, Notes,
                                        CreatedByUserId, AssignedToUserId, CreatedAt,
                                        IsCompleted, CompletedAt, CompletedByUserId
                                 FROM Bookings
                                 WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return Map(r);
                    }
                }
            }
        }

        // ✅ Used by Staff dashboard “My Tasks”
        public List<Booking> GetForStaff(int staffUserId, bool includeCompleted = false)
        {
            var list = new List<Booking>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, ClientId, ServiceEventId, ScheduledDate, Notes,
                                        CreatedByUserId, AssignedToUserId, CreatedAt,
                                        IsCompleted, CompletedAt, CompletedByUserId
                                 FROM Bookings
                                 WHERE (AssignedToUserId = @uid OR (AssignedToUserId IS NULL AND CreatedByUserId = @uid))
                                   AND (@includeCompleted = 1 OR IsCompleted = 0)
                                 ORDER BY ScheduledDate ASC, Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", staffUserId);
                    cmd.Parameters.AddWithValue("@includeCompleted", includeCompleted);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(Map(r));
                    }
                }
            }

            return list;
        }

        // ✅ Used by admin/staff views filtering "created by"
        public List<Booking> GetByCreator(int creatorUserId)
        {
            var list = new List<Booking>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, ClientId, ServiceEventId, ScheduledDate, Notes,
                                        CreatedByUserId, AssignedToUserId, CreatedAt,
                                        IsCompleted, CompletedAt, CompletedByUserId
                                 FROM Bookings
                                 WHERE CreatedByUserId = @uid
                                 ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", creatorUserId);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(Map(r));
                    }
                }
            }

            return list;
        }

        public Booking Add(Booking b)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO Bookings
                                    (ClientId, ServiceEventId, ScheduledDate, Notes,
                                     CreatedByUserId, AssignedToUserId,
                                     IsCompleted, CompletedAt, CompletedByUserId)
                                 VALUES
                                    (@clientId, @serviceEventId, @scheduledDate, @notes,
                                     @createdByUserId, @assignedToUserId,
                                     @isCompleted, @completedAt, @completedByUserId);
                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@clientId", b.ClientId);
                    cmd.Parameters.AddWithValue("@serviceEventId", b.ServiceEventId);
                    cmd.Parameters.AddWithValue("@scheduledDate", b.ScheduledDate);
                    cmd.Parameters.AddWithValue("@notes", b.Notes ?? string.Empty);

                    cmd.Parameters.AddWithValue("@createdByUserId", b.CreatedByUserId);
                    cmd.Parameters.AddWithValue("@assignedToUserId", (object?)b.AssignedToUserId ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@isCompleted", b.IsCompleted);
                    cmd.Parameters.AddWithValue("@completedAt", (object?)b.CompletedAt ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@completedByUserId", (object?)b.CompletedByUserId ?? DBNull.Value);

                    b.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            AuditTrail.Log("Add", "Booking", b.Id, $"Booking #{b.Id}", DescribeBooking(b));
            return b;
        }

        public bool Update(Booking b)
        {
            var before = GetById(b.Id);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"UPDATE Bookings
                                 SET ClientId=@clientId,
                                     ServiceEventId=@serviceEventId,
                                     ScheduledDate=@scheduledDate,
                                     Notes=@notes,
                                     CreatedByUserId=@createdByUserId,
                                     AssignedToUserId=@assignedToUserId,
                                     IsCompleted=@isCompleted,
                                     CompletedAt=@completedAt,
                                     CompletedByUserId=@completedByUserId
                                 WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", b.Id);
                    cmd.Parameters.AddWithValue("@clientId", b.ClientId);
                    cmd.Parameters.AddWithValue("@serviceEventId", b.ServiceEventId);
                    cmd.Parameters.AddWithValue("@scheduledDate", b.ScheduledDate);
                    cmd.Parameters.AddWithValue("@notes", b.Notes ?? string.Empty);

                    cmd.Parameters.AddWithValue("@createdByUserId", b.CreatedByUserId);
                    cmd.Parameters.AddWithValue("@assignedToUserId", (object?)b.AssignedToUserId ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@isCompleted", b.IsCompleted);
                    cmd.Parameters.AddWithValue("@completedAt", (object?)b.CompletedAt ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@completedByUserId", (object?)b.CompletedByUserId ?? DBNull.Value);

                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Update", "Booking", b.Id, $"Booking #{b.Id}", $"Before: {DescribeBooking(before)}\nAfter: {DescribeBooking(b)}");
                    return ok;
                }
            }
        }

        public bool Delete(int id)
        {
            var before = GetById(id);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // If Payments references BookingId, delete payments first
                using (SqlCommand cmdPay = new SqlCommand("DELETE FROM Payments WHERE BookingId=@id", conn))
                {
                    cmdPay.Parameters.AddWithValue("@id", id);
                    cmdPay.ExecuteNonQuery();
                }

                using (SqlCommand cmdFeedback = new SqlCommand("IF OBJECT_ID('dbo.ClientFeedback', 'U') IS NOT NULL DELETE FROM ClientFeedback WHERE BookingId=@id", conn))
                {
                    cmdFeedback.Parameters.AddWithValue("@id", id);
                    cmdFeedback.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM Bookings WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Delete", "Booking", id, $"Booking #{id}", DescribeBooking(before));
                    return ok;
                }
            }
        }

        // ✅ Controller expects this
        public bool SetCompleted(int bookingId, int completedByUserId, bool isCompleted = true)
        {
            var before = GetById(bookingId);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"UPDATE Bookings
                                 SET IsCompleted=@isCompleted,
                                     CompletedAt=@completedAt,
                                     CompletedByUserId=@completedByUserId
                                 WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", bookingId);
                    cmd.Parameters.AddWithValue("@isCompleted", isCompleted);

                    if (isCompleted)
                    {
                        cmd.Parameters.AddWithValue("@completedAt", DateTime.Now);
                        cmd.Parameters.AddWithValue("@completedByUserId", completedByUserId);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@completedAt", DBNull.Value);
                        cmd.Parameters.AddWithValue("@completedByUserId", DBNull.Value);
                    }

                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                    {
                        var after = GetById(bookingId);
                        AuditTrail.Log(isCompleted ? "Complete" : "Reopen", "Booking", bookingId, $"Booking #{bookingId}", $"Before: {DescribeBooking(before)}\nAfter: {DescribeBooking(after)}", completedByUserId);
                    }
                    return ok;
                }
            }
        }

        public List<Booking> Search(string keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();
            if (keyword.Length == 0) return GetAll();

            var list = new List<Booking>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, ClientId, ServiceEventId, ScheduledDate, Notes,
                                        CreatedByUserId, AssignedToUserId, CreatedAt,
                                        IsCompleted, CompletedAt, CompletedByUserId
                                 FROM Bookings
                                 WHERE Notes LIKE @kw
                                    OR CAST(Id AS NVARCHAR(20)) LIKE @kw
                                 ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(Map(r));
                    }
                }
            }

            return list;
        }

        private static string DescribeBooking(Booking? booking)
        {
            if (booking == null) return "No details";
            string scheduled = booking.ScheduledDate == default ? "N/A" : booking.ScheduledDate.ToString("MMM dd, yyyy hh:mm tt");
            string assigned = booking.AssignedToUserId.HasValue ? booking.AssignedToUserId.Value.ToString() : "Unassigned";
            string status = booking.IsCompleted ? "Completed" : "Pending";
            return $"ClientId: {booking.ClientId}; ServiceEventId: {booking.ServiceEventId}; Scheduled: {scheduled}; AssignedTo: {assigned}; Status: {status}";
        }

        private static Booking Map(SqlDataReader r)
        {
            return new Booking
            {
                Id = Convert.ToInt32(r["Id"]),
                ClientId = Convert.ToInt32(r["ClientId"]),
                ServiceEventId = Convert.ToInt32(r["ServiceEventId"]),
                ScheduledDate = Convert.ToDateTime(r["ScheduledDate"]),
                Notes = r["Notes"]?.ToString() ?? string.Empty,
                CreatedByUserId = Convert.ToInt32(r["CreatedByUserId"]),
                AssignedToUserId = r["AssignedToUserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["AssignedToUserId"]),
                CreatedAt = r["CreatedAt"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CreatedAt"]),
                IsCompleted = Convert.ToBoolean(r["IsCompleted"]),
                CompletedAt = r["CompletedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["CompletedAt"]),
                CompletedByUserId = r["CompletedByUserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["CompletedByUserId"])
            };
        }
    }
}