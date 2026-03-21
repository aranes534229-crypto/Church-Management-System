using ChurchMS1.Models;
using ChurchMS1.Repositories;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ChurchMS1.Controllers
{
    public class UserController
    {
        private readonly UserRepository _repo;

        public UserController(UserRepository repo)
        {
            _repo = repo;
        }

        public List<User> GetAll() => _repo.GetAll();
        public List<User> Search(string keyword) => _repo.Search(keyword);

        public void Delete(int id)
        {
            if (!_repo.Delete(id))
                throw new Exception("User not found.");
        }

        public User Add(string fullName, string username, string password, string role, string status)
        {
            var u = new User
            {
                FullName = (fullName ?? "").Trim(),
                Username = NormalizeUsername(username), // ✅ normalize username (case-insensitive uniqueness)
                Password = (password ?? "").Trim(),
                Role = (role ?? "").Trim(),
                Status = string.IsNullOrWhiteSpace(status) ? "Active" : status.Trim()
            };

            Validate(u);

            // ✅ Unique username check
            if (_repo.UsernameExists(u.Username))
                throw new Exception("Username already exists. Please choose a unique username.");

            return _repo.Add(u);
        }

        public void Update(int id, string fullName, string username, string password, string role, string status)
        {
            var u = new User
            {
                Id = id,
                FullName = (fullName ?? "").Trim(),
                Username = NormalizeUsername(username), // ✅ normalize username
                Password = (password ?? "").Trim(),
                Role = (role ?? "").Trim(),
                Status = string.IsNullOrWhiteSpace(status) ? "Active" : status.Trim()
            };

            Validate(u);

            // ✅ Unique username check (excluding the current user)
            if (_repo.UsernameExists(u.Username, excludeId: id))
                throw new Exception("Username already exists. Please choose a unique username.");

            if (!_repo.Update(u))
                throw new Exception("User not found.");
        }

        private static string NormalizeUsername(string username)
        {
            // trims + makes lowercase so Admin/admin are treated same
            return (username ?? "").Trim().ToLowerInvariant();
        }

        private static void Validate(User u)
        {
            if (string.IsNullOrWhiteSpace(u.FullName))
                throw new Exception("Full name is required.");

            if (string.IsNullOrWhiteSpace(u.Username))
                throw new Exception("Username is required.");

            if (string.IsNullOrWhiteSpace(u.Password))
                throw new Exception("Password is required.");

            if (string.IsNullOrWhiteSpace(u.Role))
                throw new Exception("Role is required.");

            if (string.IsNullOrWhiteSpace(u.Status))
                u.Status = "Active";

            // ✅ Strong password validation
            ValidateStrongPassword(u.Password);
        }

        private static void ValidateStrongPassword(string password)
        {
            // Must be: 8+ chars, 1 uppercase, 1 lowercase, 1 number, 1 special char
            var pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$";

            if (!Regex.IsMatch(password, pattern))
                throw new Exception("Password must be at least 8 characters and include uppercase, lowercase, number, and special character.");
        }
    }
}