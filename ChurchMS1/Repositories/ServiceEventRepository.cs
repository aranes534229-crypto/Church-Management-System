using ChurchMS1.Models;
using ChurchMS1.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ChurchMS1.Repositories
{
    public class ServiceEventRepository
    {
        private static string StatusFromBool(bool isActive) => isActive ? "Active" : "Inactive";
        private static bool BoolFromStatus(string? status) =>
            string.Equals(status?.Trim(), "Active", StringComparison.OrdinalIgnoreCase);

        public List<ServiceEventItem> GetAll()
        {
            var items = new List<ServiceEventItem>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, Name, Category, BasePrice, EventDate,
                                        PromotionEnabled, DiscountType, DiscountValue,
                                        PromoStartDate, PromoEndDate, IsActive
                                 FROM ServiceEvents
                                 ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(Map(reader));
                    }
                }
            }

            return items;
        }

        public ServiceEventItem? GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, Name, Category, BasePrice, EventDate,
                                        PromotionEnabled, DiscountType, DiscountValue,
                                        PromoStartDate, PromoEndDate, IsActive
                                 FROM ServiceEvents
                                 WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        return Map(reader);
                    }
                }
            }
        }

        public ServiceEventItem Add(ServiceEventItem item)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO ServiceEvents
                                    (Name, Category, BasePrice, EventDate,
                                     PromotionEnabled, DiscountType, DiscountValue,
                                     PromoStartDate, PromoEndDate, IsActive)
                                 VALUES
                                    (@name, @category, @basePrice, @eventDate,
                                     @promoEnabled, @discountType, @discountValue,
                                     @promoStart, @promoEnd, @isActive);
                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    FillParams(cmd, item);
                    item.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            AuditTrail.Log("Add", "Service / Event", item.Id, item.Name ?? $"Service/Event #{item.Id}", Describe(item));
            return item;
        }

        public bool Update(ServiceEventItem item)
        {
            var before = GetById(item.Id);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"UPDATE ServiceEvents
                                 SET Name = @name,
                                     Category = @category,
                                     BasePrice = @basePrice,
                                     EventDate = @eventDate,
                                     PromotionEnabled = @promoEnabled,
                                     DiscountType = @discountType,
                                     DiscountValue = @discountValue,
                                     PromoStartDate = @promoStart,
                                     PromoEndDate = @promoEnd,
                                     IsActive = @isActive
                                 WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", item.Id);
                    FillParams(cmd, item);
                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Update", "Service / Event", item.Id, item.Name ?? $"Service/Event #{item.Id}", $"Before: {Describe(before)}\nAfter: {Describe(item)}");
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

                string query = "DELETE FROM ServiceEvents WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Delete", "Service / Event", id, before?.Name ?? $"Service/Event #{id}", Describe(before));
                    return ok;
                }
            }
        }

        // ✅ Controller expects this method
        public bool ToggleStatus(int id)
        {
            var item = GetById(id);
            if (item == null) return false;

            item.Status = string.Equals(item.Status, "Active", StringComparison.OrdinalIgnoreCase)
                ? "Inactive"
                : "Active";

            return Update(item);
        }

        public List<ServiceEventItem> Search(string keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();
            if (keyword.Length == 0) return GetAll();

            var items = new List<ServiceEventItem>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, Name, Category, BasePrice, EventDate,
                                        PromotionEnabled, DiscountType, DiscountValue,
                                        PromoStartDate, PromoEndDate, IsActive
                                 FROM ServiceEvents
                                 WHERE Name LIKE @kw OR Category LIKE @kw
                                 ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(Map(reader));
                        }
                    }
                }
            }

            return items;
        }

        private static string Describe(ServiceEventItem? item)
        {
            if (item == null) return "No details";
            string eventDate = item.EventDate.HasValue ? item.EventDate.Value.ToString("MMM dd, yyyy") : "N/A";
            return $"Category: {item.Category}; Price: {item.BasePrice:N2}; Event Date: {eventDate}; Status: {item.Status}";
        }

        // ---------- Helpers ----------

        private static ServiceEventItem Map(SqlDataReader reader)
        {
            return new ServiceEventItem
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString() ?? string.Empty,
                Category = reader["Category"].ToString() ?? "Service",
                BasePrice = Convert.ToDecimal(reader["BasePrice"]),
                EventDate = reader["EventDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["EventDate"]),
                PromotionEnabled = Convert.ToBoolean(reader["PromotionEnabled"]),
                DiscountType = reader["DiscountType"].ToString() ?? "Percentage",
                DiscountValue = Convert.ToDecimal(reader["DiscountValue"]),
                PromoStartDate = reader["PromoStartDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["PromoStartDate"]),
                PromoEndDate = reader["PromoEndDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["PromoEndDate"]),
                Status = StatusFromBool(Convert.ToBoolean(reader["IsActive"]))
            };
        }

        private static void FillParams(SqlCommand cmd, ServiceEventItem item)
        {
            cmd.Parameters.AddWithValue("@name", item.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@category", item.Category ?? "Service");
            cmd.Parameters.AddWithValue("@basePrice", item.BasePrice);

            if (item.EventDate.HasValue)
                cmd.Parameters.AddWithValue("@eventDate", item.EventDate.Value);
            else
                cmd.Parameters.AddWithValue("@eventDate", DBNull.Value);

            cmd.Parameters.AddWithValue("@promoEnabled", item.PromotionEnabled);
            cmd.Parameters.AddWithValue("@discountType", item.DiscountType ?? "Percentage");
            cmd.Parameters.AddWithValue("@discountValue", item.DiscountValue);

            cmd.Parameters.AddWithValue("@promoStart", item.PromoStartDate.HasValue ? item.PromoStartDate.Value : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@promoEnd", item.PromoEndDate.HasValue ? item.PromoEndDate.Value : (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@isActive", BoolFromStatus(item.Status));
        }
    }
}