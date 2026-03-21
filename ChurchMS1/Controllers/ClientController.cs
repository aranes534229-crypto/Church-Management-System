using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ChurchMS1.Models;
using ChurchMS1.Repositories;

namespace ChurchMS1.Controllers
{
    public class ClientController
    {
        private readonly ClientRepository _repo;

        public ClientController(ClientRepository repo)
        {
            _repo = repo;
        }

        public void Delete(int id)
        {
            if (!_repo.Delete(id))
                throw new Exception("Client not found.");
        }

        public List<Client> GetAll() => _repo.GetAll();
        public List<Client> Search(string keyword) => _repo.Search(keyword);

        public Client Add(string fullName, string serviceType, string contactNo, string email, string address, string notes)
        {
            var c = new Client
            {
                FullName = (fullName ?? "").Trim(),
                ServiceType = (serviceType ?? "").Trim(),
                ContactNo = (contactNo ?? "").Trim(),
                Email = (email ?? "").Trim(),
                Address = (address ?? "").Trim(),
                Notes = (notes ?? "").Trim(),
                Status = "Active"
            };

            Validate(c);
            return _repo.Add(c);
        }

        public void Update(int id, string fullName, string serviceType, string contactNo, string email, string address, string notes)
        {
            var c = new Client
            {
                Id = id,
                FullName = (fullName ?? "").Trim(),
                ServiceType = (serviceType ?? "").Trim(),
                ContactNo = (contactNo ?? "").Trim(),
                Email = (email ?? "").Trim(),
                Address = (address ?? "").Trim(),
                Notes = (notes ?? "").Trim(),
                Status = "Active"
            };

            Validate(c);

            if (!_repo.Update(c))
                throw new Exception("Client not found.");
        }

        private static void Validate(Client c)
        {
            if (string.IsNullOrWhiteSpace(c.FullName)) throw new Exception("Full name is required.");
            if (c.FullName.Length > 120) throw new Exception("Full name is too long.");

            if (string.IsNullOrWhiteSpace(c.ServiceType)) throw new Exception("Service Type is required.");
            if (c.ServiceType.Length > 60) throw new Exception("Service Type is too long.");

            if (string.IsNullOrWhiteSpace(c.ContactNo)) throw new Exception("Contact No. is required.");

            // Allow digits, spaces, +, -, ( )
            if (!Regex.IsMatch(c.ContactNo, @"^[0-9\s\-\+\(\)]{7,20}$"))
                throw new Exception("Contact number format is invalid.");

            if (string.IsNullOrWhiteSpace(c.Email)) throw new Exception("Email is required.");
            if (c.Email.Length > 160) throw new Exception("Email is too long.");

            // Basic email format check
            if (!Regex.IsMatch(c.Email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                throw new Exception("Email format is invalid.");

            if (string.IsNullOrWhiteSpace(c.Address)) throw new Exception("Address is required.");
            if (c.Address.Length > 200) throw new Exception("Address is too long.");

            if (c.Notes.Length > 500) throw new Exception("Notes is too long.");
        }
    }
}
