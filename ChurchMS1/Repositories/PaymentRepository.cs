using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ChurchMS1.Models;
using ChurchMS1.Security;

namespace ChurchMS1.Repositories
{
    public class PaymentRepository
    {
        public List<Payment> GetAll()
        {
            var list = new List<Payment>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
SELECT  Id,
        ClientId,
        ServiceEventId,
        BookingId,
        Amount,
        PaidAt,
        CreatedByUserId,
        CreatedAt,
        IsVerified,
        VerifiedByUserId,
        VerifiedAt
FROM dbo.Payments
ORDER BY Id DESC;";

                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(Map(r));
                }
            }

            return list;
        }

        public Payment? GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
SELECT  Id, ClientId, ServiceEventId, BookingId, Amount, PaidAt,
        CreatedByUserId, CreatedAt, IsVerified, VerifiedByUserId, VerifiedAt
FROM dbo.Payments
WHERE Id = @id;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return Map(r);
                    }
                }
            }
        }

        public List<Payment> GetByCreator(int createdByUserId)
        {
            var list = new List<Payment>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
SELECT  Id, ClientId, ServiceEventId, BookingId, Amount, PaidAt,
        CreatedByUserId, CreatedAt, IsVerified, VerifiedByUserId, VerifiedAt
FROM dbo.Payments
WHERE CreatedByUserId = @uid
ORDER BY Id DESC;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", createdByUserId);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(Map(r));
                    }
                }
            }

            return list;
        }

        public Payment Add(Payment p)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
INSERT INTO dbo.Payments
(
    BookingId,
    Amount,
    PaidAt,
    CreatedByUserId,
    ClientId,
    ServiceEventId,
    IsVerified,
    VerifiedByUserId,
    VerifiedAt,
    CreatedAt
)
VALUES
(
    @bookingId,
    @amount,
    @paidAt,
    @createdByUserId,
    @clientId,
    @serviceEventId,
    @isVerified,
    @verifiedByUserId,
    @verifiedAt,
    @createdAt
);

SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@bookingId", (object?)p.BookingId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@amount", p.Amount);
                    cmd.Parameters.AddWithValue("@paidAt", p.PaidAt);

                    cmd.Parameters.AddWithValue("@createdByUserId", p.CreatedByUserId);
                    cmd.Parameters.AddWithValue("@clientId", p.ClientId);
                    cmd.Parameters.AddWithValue("@serviceEventId", p.ServiceEventId);

                    cmd.Parameters.AddWithValue("@isVerified", p.IsVerified);
                    cmd.Parameters.AddWithValue("@verifiedByUserId", (object?)p.VerifiedByUserId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@verifiedAt", (object?)p.VerifiedAt ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@createdAt", p.CreatedAt);

                    p.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            AuditTrail.Log("Add", "Payment", p.Id, $"Payment #{p.Id}", DescribePayment(p), p.CreatedByUserId);
            return p;
        }

        public bool Update(Payment p)
        {
            var before = GetById(p.Id);

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
UPDATE dbo.Payments
SET
    BookingId        = @bookingId,
    Amount           = @amount,
    PaidAt           = @paidAt,
    CreatedByUserId  = @createdByUserId,
    ClientId         = @clientId,
    ServiceEventId   = @serviceEventId,
    IsVerified       = @isVerified,
    VerifiedByUserId = @verifiedByUserId,
    VerifiedAt       = @verifiedAt
WHERE Id = @id;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", p.Id);
                    cmd.Parameters.AddWithValue("@bookingId", (object?)p.BookingId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@amount", p.Amount);
                    cmd.Parameters.AddWithValue("@paidAt", p.PaidAt);

                    cmd.Parameters.AddWithValue("@createdByUserId", p.CreatedByUserId);
                    cmd.Parameters.AddWithValue("@clientId", p.ClientId);
                    cmd.Parameters.AddWithValue("@serviceEventId", p.ServiceEventId);

                    cmd.Parameters.AddWithValue("@isVerified", p.IsVerified);
                    cmd.Parameters.AddWithValue("@verifiedByUserId", (object?)p.VerifiedByUserId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@verifiedAt", (object?)p.VerifiedAt ?? DBNull.Value);

                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Update", "Payment", p.Id, $"Payment #{p.Id}", $"Before: {DescribePayment(before)}\nAfter: {DescribePayment(p)}", p.CreatedByUserId);
                    return ok;
                }
            }
        }

        public bool Delete(int id)
        {
            var before = GetById(id);

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"DELETE FROM dbo.Payments WHERE Id = @id;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Delete", "Payment", id, $"Payment #{id}", DescribePayment(before), before?.CreatedByUserId);
                    return ok;
                }
            }
        }

        public bool Verify(int paymentId, int verifiedByUserId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
UPDATE dbo.Payments
SET IsVerified = 1,
    VerifiedByUserId = @uid,
    VerifiedAt = GETDATE()
WHERE Id = @id;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", paymentId);
                    cmd.Parameters.AddWithValue("@uid", verifiedByUserId);
                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                    {
                        var after = GetById(paymentId);
                        AuditTrail.Log("Verify", "Payment", paymentId, $"Payment #{paymentId}", DescribePayment(after), verifiedByUserId);
                    }
                    return ok;
                }
            }
        }

        public bool Unverify(int paymentId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
UPDATE dbo.Payments
SET IsVerified = 0,
    VerifiedByUserId = NULL,
    VerifiedAt = NULL
WHERE Id = @id;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", paymentId);
                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                    {
                        var after = GetById(paymentId);
                        AuditTrail.Log("Unverify", "Payment", paymentId, $"Payment #{paymentId}", DescribePayment(after));
                    }
                    return ok;
                }
            }
        }

        private static string DescribePayment(Payment? payment)
        {
            if (payment == null) return "No details";
            string booking = payment.BookingId.HasValue ? payment.BookingId.Value.ToString() : "N/A";
            string verified = payment.IsVerified ? "Verified" : "Unverified";
            return $"ClientId: {payment.ClientId}; ServiceEventId: {payment.ServiceEventId}; BookingId: {booking}; Amount: {payment.Amount:N2}; PaidAt: {payment.PaidAt:MMM dd, yyyy hh:mm tt}; Status: {verified}";
        }

        private static Payment Map(SqlDataReader r)
        {
            return new Payment
            {
                Id = Convert.ToInt32(r["Id"]),
                ClientId = Convert.ToInt32(r["ClientId"]),
                ServiceEventId = Convert.ToInt32(r["ServiceEventId"]),
                BookingId = r["BookingId"] == DBNull.Value ? null : (int?)Convert.ToInt32(r["BookingId"]),
                Amount = Convert.ToDecimal(r["Amount"]),
                PaidAt = r["PaidAt"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["PaidAt"]),
                CreatedByUserId = Convert.ToInt32(r["CreatedByUserId"]),
                CreatedAt = r["CreatedAt"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["CreatedAt"]),
                IsVerified = r["IsVerified"] != DBNull.Value && Convert.ToBoolean(r["IsVerified"]),
                VerifiedByUserId = r["VerifiedByUserId"] == DBNull.Value ? null : (int?)Convert.ToInt32(r["VerifiedByUserId"]),
                VerifiedAt = r["VerifiedAt"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(r["VerifiedAt"]),
            };
        }
    }
}