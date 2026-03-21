using ChurchMS1.Models;
using ChurchMS1.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ChurchMS1.Repositories
{
    public class ClientRepository
    {
        public List<Client> GetAll()
        {
            var clients = new List<Client>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, FullName, ServiceType, ContactNo, Email, Address, Notes, IsActive
                                 FROM Clients
                                 ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clients.Add(new Client
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"].ToString(),
                            ServiceType = reader["ServiceType"].ToString(),
                            ContactNo = reader["ContactNo"].ToString(),
                            Email = reader["Email"].ToString(),
                            Address = reader["Address"].ToString(),
                            Notes = reader["Notes"].ToString(),
                            Status = Convert.ToBoolean(reader["IsActive"]) ? "Active" : "Inactive"
                        });
                    }
                }
            }

            return clients;
        }

        public Client? GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, FullName, ServiceType, ContactNo, Email, Address, Notes, IsActive
                                 FROM Clients
                                 WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;

                        return new Client
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"].ToString(),
                            ServiceType = reader["ServiceType"].ToString(),
                            ContactNo = reader["ContactNo"].ToString(),
                            Email = reader["Email"].ToString(),
                            Address = reader["Address"].ToString(),
                            Notes = reader["Notes"].ToString(),
                            Status = Convert.ToBoolean(reader["IsActive"]) ? "Active" : "Inactive"
                        };
                    }
                }
            }
        }

        public Client Add(Client client)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO Clients (FullName, ServiceType, ContactNo, Email, Address, Notes, IsActive)
                                 VALUES (@fullName, @serviceType, @contactNo, @email, @address, @notes, @isActive);
                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@fullName", client.FullName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@serviceType", client.ServiceType ?? string.Empty);
                    cmd.Parameters.AddWithValue("@contactNo", client.ContactNo ?? string.Empty);
                    cmd.Parameters.AddWithValue("@email", client.Email ?? string.Empty);
                    cmd.Parameters.AddWithValue("@address", client.Address ?? string.Empty);
                    cmd.Parameters.AddWithValue("@notes", client.Notes ?? string.Empty);

                    bool isActive = string.Equals(client.Status?.Trim(), "Active", StringComparison.OrdinalIgnoreCase);
                    cmd.Parameters.AddWithValue("@isActive", isActive);

                    client.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            AuditTrail.Log("Add", "Client", client.Id, client.FullName ?? $"Client #{client.Id}", Describe(client));
            return client;
        }

        public bool Update(Client client)
        {
            var before = GetById(client.Id);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"UPDATE Clients
                                 SET FullName=@fullName,
                                     ServiceType=@serviceType,
                                     ContactNo=@contactNo,
                                     Email=@email,
                                     Address=@address,
                                     Notes=@notes,
                                     IsActive=@isActive
                                 WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", client.Id);
                    cmd.Parameters.AddWithValue("@fullName", client.FullName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@serviceType", client.ServiceType ?? string.Empty);
                    cmd.Parameters.AddWithValue("@contactNo", client.ContactNo ?? string.Empty);
                    cmd.Parameters.AddWithValue("@email", client.Email ?? string.Empty);
                    cmd.Parameters.AddWithValue("@address", client.Address ?? string.Empty);
                    cmd.Parameters.AddWithValue("@notes", client.Notes ?? string.Empty);

                    bool isActive = string.Equals(client.Status?.Trim(), "Active", StringComparison.OrdinalIgnoreCase);
                    cmd.Parameters.AddWithValue("@isActive", isActive);

                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Update", "Client", client.Id, client.FullName ?? $"Client #{client.Id}", $"Before: {Describe(before)}\nAfter: {Describe(client)}");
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

                using (SqlCommand cmdFeedback = new SqlCommand("IF OBJECT_ID('dbo.ClientFeedback', 'U') IS NOT NULL DELETE FROM ClientFeedback WHERE ClientId=@id", conn))
                {
                    cmdFeedback.Parameters.AddWithValue("@id", id);
                    cmdFeedback.ExecuteNonQuery();
                }

                string query = "DELETE FROM Clients WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    bool ok = cmd.ExecuteNonQuery() > 0;
                    if (ok)
                        AuditTrail.Log("Delete", "Client", id, before?.FullName ?? $"Client #{id}", Describe(before));
                    return ok;
                }
            }
        }

        private static string Describe(Client? client)
        {
            if (client == null) return "No details";
            return $"Service Type: {client.ServiceType}; Contact: {client.ContactNo}; Email: {client.Email}; Status: {client.Status}";
        }

        public List<Client> Search(string keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();
            if (keyword.Length == 0) return GetAll();

            var clients = new List<Client>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, FullName, ServiceType, ContactNo, Email, Address, Notes, IsActive
                                 FROM Clients
                                 WHERE FullName LIKE @kw
                                    OR ServiceType LIKE @kw
                                    OR ContactNo LIKE @kw
                                    OR Email LIKE @kw
                                    OR Address LIKE @kw
                                    OR Notes LIKE @kw
                                 ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clients.Add(new Client
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = reader["FullName"].ToString(),
                                ServiceType = reader["ServiceType"].ToString(),
                                ContactNo = reader["ContactNo"].ToString(),
                                Email = reader["Email"].ToString(),
                                Address = reader["Address"].ToString(),
                                Notes = reader["Notes"].ToString(),
                                Status = Convert.ToBoolean(reader["IsActive"]) ? "Active" : "Inactive"
                            });
                        }
                    }
                }
            }

            return clients;
        }
    }
}