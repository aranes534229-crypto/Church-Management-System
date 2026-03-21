using ChurchMS1.Models;
using ChurchMS1.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ChurchMS1.Repositories
{
    public class ClientFeedbackRepository
    {
        public ClientFeedback Add(ClientFeedback feedback)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"INSERT INTO ClientFeedback
                                    (ClientId, BookingId, Rating, Comment, FeedbackChannel, FollowUpNeeded, RecordedByUserId, CreatedAt)
                                   VALUES
                                    (@clientId, @bookingId, @rating, @comment, @feedbackChannel, @followUpNeeded, @recordedByUserId, @createdAt);
                                   SELECT SCOPE_IDENTITY();";

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@clientId", feedback.ClientId);
            cmd.Parameters.AddWithValue("@bookingId", (object?)feedback.BookingId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@rating", feedback.Rating);
            cmd.Parameters.AddWithValue("@comment", feedback.Comment ?? string.Empty);
            cmd.Parameters.AddWithValue("@feedbackChannel", feedback.FeedbackChannel ?? "In Person");
            cmd.Parameters.AddWithValue("@followUpNeeded", feedback.FollowUpNeeded);
            cmd.Parameters.AddWithValue("@recordedByUserId", feedback.RecordedByUserId);
            cmd.Parameters.AddWithValue("@createdAt", feedback.CreatedAt == default ? DateTime.Now : feedback.CreatedAt);

            feedback.Id = Convert.ToInt32(cmd.ExecuteScalar());
            AuditTrail.Log("Record Feedback", "Client Feedback", feedback.Id, $"Feedback #{feedback.Id}", DescribeFeedback(feedback), feedback.RecordedByUserId);
            return feedback;
        }

        public List<ClientFeedback> GetByClientId(int clientId)
        {
            var list = new List<ClientFeedback>();

            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"SELECT Id, ClientId, BookingId, Rating, Comment, FeedbackChannel, FollowUpNeeded, IsFollowUpResolved, ResolvedByUserId, ResolvedAt, RecordedByUserId, CreatedAt
                                   FROM ClientFeedback
                                   WHERE ClientId = @clientId
                                   ORDER BY CreatedAt DESC, Id DESC";

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@clientId", clientId);

            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));

            return list;
        }

        public List<ClientFeedback> GetByBookingId(int bookingId)
        {
            var list = new List<ClientFeedback>();

            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"SELECT Id, ClientId, BookingId, Rating, Comment, FeedbackChannel, FollowUpNeeded, IsFollowUpResolved, ResolvedByUserId, ResolvedAt, RecordedByUserId, CreatedAt
                                   FROM ClientFeedback
                                   WHERE BookingId = @bookingId
                                   ORDER BY CreatedAt DESC, Id DESC";

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@bookingId", bookingId);

            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));

            return list;
        }

        public ClientFeedback? GetLatestForClient(int clientId)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"SELECT TOP 1 Id, ClientId, BookingId, Rating, Comment, FeedbackChannel, FollowUpNeeded, IsFollowUpResolved, ResolvedByUserId, ResolvedAt, RecordedByUserId, CreatedAt
                                   FROM ClientFeedback
                                   WHERE ClientId = @clientId
                                   ORDER BY CreatedAt DESC, Id DESC";

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@clientId", clientId);

            using SqlDataReader r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return Map(r);
        }

        public bool HasFeedbackForBooking(int bookingId)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"SELECT COUNT(1)
                                   FROM ClientFeedback
                                   WHERE BookingId = @bookingId";

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@bookingId", bookingId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int GetOpenFollowUpCount()
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"SELECT COUNT(1)
                                   FROM ClientFeedback
                                   WHERE FollowUpNeeded = 1
                                     AND ISNULL(IsFollowUpResolved, 0) = 0";

            using SqlCommand cmd = new SqlCommand(query, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<ClientFeedbackFollowUpItem> GetOpenFollowUps()
        {
            var list = new List<ClientFeedbackFollowUpItem>();

            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"SELECT f.Id AS FeedbackId,
                                          f.ClientId,
                                          f.BookingId,
                                          ISNULL(c.FullName, 'Client #' + CAST(f.ClientId AS NVARCHAR(20))) AS ClientName,
                                          ISNULL(se.Name, CASE WHEN f.BookingId IS NULL THEN 'N/A' ELSE 'Scheduled Service / Event' END) AS ServiceEventName,
                                          f.Rating,
                                          f.Comment,
                                          f.FeedbackChannel,
                                          f.CreatedAt
                                   FROM ClientFeedback f
                                   LEFT JOIN Clients c ON c.Id = f.ClientId
                                   LEFT JOIN Bookings b ON b.Id = f.BookingId
                                   LEFT JOIN ServiceEvents se ON se.Id = b.ServiceEventId
                                   WHERE f.FollowUpNeeded = 1
                                     AND ISNULL(f.IsFollowUpResolved, 0) = 0
                                   ORDER BY f.CreatedAt DESC, f.Id DESC";

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ClientFeedbackFollowUpItem
                {
                    FeedbackId = Convert.ToInt32(r["FeedbackId"]),
                    ClientId = Convert.ToInt32(r["ClientId"]),
                    BookingId = r["BookingId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["BookingId"]),
                    ClientName = r["ClientName"]?.ToString() ?? string.Empty,
                    ServiceEventName = r["ServiceEventName"]?.ToString() ?? string.Empty,
                    Rating = Convert.ToInt32(r["Rating"]),
                    Comment = r["Comment"]?.ToString() ?? string.Empty,
                    FeedbackChannel = r["FeedbackChannel"]?.ToString() ?? string.Empty,
                    CreatedAt = r["CreatedAt"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CreatedAt"])
                });
            }

            return list;
        }

        public bool MarkFollowUpResolved(int feedbackId, int resolvedByUserId)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"UPDATE ClientFeedback
                                   SET IsFollowUpResolved = 1,
                                       ResolvedByUserId = @resolvedByUserId,
                                       ResolvedAt = @resolvedAt
                                   WHERE Id = @id
                                     AND FollowUpNeeded = 1
                                     AND ISNULL(IsFollowUpResolved, 0) = 0";

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", feedbackId);
            cmd.Parameters.AddWithValue("@resolvedByUserId", resolvedByUserId);
            cmd.Parameters.AddWithValue("@resolvedAt", DateTime.Now);
            bool ok = cmd.ExecuteNonQuery() > 0;
            if (ok)
            {
                var resolved = GetByFeedbackId(feedbackId);
                AuditTrail.Log("Resolve Follow-up", "Client Feedback", feedbackId, $"Feedback #{feedbackId}", DescribeFeedback(resolved), resolvedByUserId);
            }
            return ok;
        }

        public ClientFeedback? GetByFeedbackId(int feedbackId)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string query = @"SELECT Id, ClientId, BookingId, Rating, Comment, FeedbackChannel, FollowUpNeeded, IsFollowUpResolved, ResolvedByUserId, ResolvedAt, RecordedByUserId, CreatedAt
                                   FROM ClientFeedback
                                   WHERE Id = @id";

            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", feedbackId);

            using SqlDataReader r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return Map(r);
        }

        private static string DescribeFeedback(ClientFeedback? feedback)
        {
            if (feedback == null) return "No details";
            string booking = feedback.BookingId.HasValue ? feedback.BookingId.Value.ToString() : "N/A";
            string followUp = feedback.FollowUpNeeded ? (feedback.IsFollowUpResolved ? "Resolved" : "Pending") : "Not needed";
            return $"ClientId: {feedback.ClientId}; BookingId: {booking}; Rating: {feedback.Rating}/5; Channel: {feedback.FeedbackChannel}; Follow-up: {followUp}; Comment: {feedback.Comment}";
        }

        private static ClientFeedback Map(SqlDataReader r)
        {
            return new ClientFeedback
            {
                Id = Convert.ToInt32(r["Id"]),
                ClientId = Convert.ToInt32(r["ClientId"]),
                BookingId = r["BookingId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["BookingId"]),
                Rating = Convert.ToInt32(r["Rating"]),
                Comment = r["Comment"]?.ToString() ?? string.Empty,
                FeedbackChannel = r["FeedbackChannel"]?.ToString() ?? "In Person",
                FollowUpNeeded = Convert.ToBoolean(r["FollowUpNeeded"]),
                IsFollowUpResolved = r["IsFollowUpResolved"] != DBNull.Value && Convert.ToBoolean(r["IsFollowUpResolved"]),
                ResolvedByUserId = r["ResolvedByUserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["ResolvedByUserId"]),
                ResolvedAt = r["ResolvedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ResolvedAt"]),
                RecordedByUserId = Convert.ToInt32(r["RecordedByUserId"]),
                CreatedAt = r["CreatedAt"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
