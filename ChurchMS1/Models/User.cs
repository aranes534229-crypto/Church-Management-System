using System;

namespace ChurchMS1.Models
{
    /// <summary>
    /// User model.
    /// NOTE: Password is only used to capture user input in the UI.
    /// Passwords are stored in the database as a PBKDF2 hash (see Security/PasswordHasher.cs).
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;

        // Plaintext only in-memory during add/edit/login/change-password.
        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";

        // convenience flag (some screens map IsActive -> Status)
        public bool IsActive { get; internal set; }

        // security: force the user to change a temporary/reset password at next login
        public bool MustChangePassword { get; set; }

        // Admin recovery prompt (the answer is stored hashed in DB; this is just the prompt text)
        public string? SecurityQuestion { get; set; }
    }
}
