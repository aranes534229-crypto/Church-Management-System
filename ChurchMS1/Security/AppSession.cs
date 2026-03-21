using ChurchMS1.Models;
using ChurchMS1.Repositories;

namespace ChurchMS1.Security
{
    /// <summary>
    /// Simple in-memory session for the currently signed-in user.
    /// </summary>
    public static class AppSession
    {
        public static User? CurrentUser { get; private set; }

        public static bool IsSignedIn => CurrentUser != null;

        public static bool IsAdmin => (CurrentUser?.Role ?? string.Empty)
            .Trim().Equals("Admin", System.StringComparison.OrdinalIgnoreCase);

        public static bool IsStaff => (CurrentUser?.Role ?? string.Empty)
            .Trim().Equals("Staff", System.StringComparison.OrdinalIgnoreCase);

        public static void SignIn(User user)
        {
            CurrentUser = user;

            try
            {
                if (AppData.AuditLogsRepo != null)
                {
                    AuditTrail.Log(
                        action: "Login",
                        entityType: "Session",
                        entityId: user.Id,
                        entityName: user.FullName ?? user.Username ?? $"User #{user.Id}",
                        details: $"User logged in as {user.Role}.",
                        userId: user.Id,
                        userDisplayName: user.FullName ?? user.Username);
                }
            }
            catch
            {
                // keep authentication flow stable
            }
        }

        public static void SignOut()
        {
            var user = CurrentUser;

            try
            {
                if (user != null)
                {
                    AuditTrail.Log(
                        action: "Logout",
                        entityType: "Session",
                        entityId: user.Id,
                        entityName: user.FullName ?? user.Username ?? $"User #{user.Id}",
                        details: "User signed out.",
                        userId: user.Id,
                        userDisplayName: user.FullName ?? user.Username);
                }
            }
            catch
            {
                // keep sign-out stable
            }

            CurrentUser = null;
        }
    }
}
